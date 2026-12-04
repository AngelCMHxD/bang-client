// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.IO;
using System.Linq;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Graphics.Textures;
using osu.Framework.Localisation;
using osu.Framework.Platform;
using osu.Framework.Screens;
using osu.Game.Configuration;
using osu.Game.Graphics;
using osu.Game.Graphics.Containers;
using osu.Game.Graphics.UserInterfaceV2;
using osu.Game.IO;
using osu.Game.Localisation;
using osu.Game.Overlays.Dialog;
using osu.Game.Overlays.Settings.Sections.Maintenance;
using osu.Game.Overlays.Settings.Sections.Online;
using osu.Game.Screens;

namespace osu.Game.Overlays.Settings.Sections
{
    public partial class BangSection : SettingsSection
    {
        public override LocalisableString Header => @"bang!";

        public override Drawable CreateIcon() => new BangLogoIcon();

        public BangSection()
        {
            Children = new Drawable[]
            {
                new ServerSettings(),
                new BangClientSettings(),
                new BangStorageSettings(),
            };
        }

        private partial class BangLogoIcon : Sprite
        {
            [BackgroundDependencyLoader]
            private void load(TextureStore textures)
            {
                Texture = textures.Get(@"Menu/logo");
            }
        }

        private partial class BangClientSettings : SettingsSubsection
        {
            protected override LocalisableString Header => @"Client";

            [BackgroundDependencyLoader]
            private void load(OsuConfigManager config)
            {
                Children = new Drawable[]
                {
                    new SettingsItemV2(new FormCheckBox
                    {
                        Caption = UserInterfaceStrings.ShowStartupDisclaimer,
                        Current = config.GetBindable<bool>(OsuSetting.ShowStartupDisclaimer),
                    })
                    {
                        Keywords = new[] { "disclaimer", "intro", "startup", "boot", "bang" },
                    },
                };
            }
        }

        private partial class BangStorageSettings : SettingsSubsection
        {
            protected override LocalisableString Header => @"Shared osu!lazer Folder (Experimental)";

            [BackgroundDependencyLoader]
            private void load(Storage storage, IDialogOverlay? dialogOverlay, OsuGame? game, IPerformFromScreenRunner? performer)
            {
                var osuStorage = storage as OsuStorage;
                string? linkedPath = osuStorage?.CustomStoragePath;
                bool isLinked = !string.IsNullOrEmpty(linkedPath);

                if (isLinked)
                {
                    Add(new OsuTextFlowContainer(cp => cp.Font = OsuFont.Default.With(size: 14))
                    {
                        RelativeSizeAxes = Axes.X,
                        AutoSizeAxes = Axes.Y,
                        Padding = new MarginPadding { Horizontal = SettingsPanel.CONTENT_MARGINS },
                        Text = $"Linked to: {linkedPath}",
                    });

                    Add(new SettingsButtonV2
                    {
                        Text = @"Unlink osu!lazer folder",
                        Action = () =>
                        {
                            if (osuStorage == null || dialogOverlay == null)
                                return;

                            dialogOverlay.Push(new ConfirmDialog(
                                "Unlink from the shared osu!lazer folder and return to bang!'s default data folder? The game will restart.",
                                () =>
                                {
                                    osuStorage.ChangeDataPath(string.Empty);
                                    game?.RestartAppWhenExited();
                                    game?.AttemptExit();
                                }));
                        },
                        Keywords = new[] { "folder", "storage", "link", "unlink", "sync", "beatmaps", "skins", "osu" },
                    });
                }
                else
                {
                    Add(new SettingsButtonV2
                    {
                        Text = @"Link to osu!lazer folder...",
                        Action = () =>
                        {
                            if (osuStorage == null || dialogOverlay == null)
                                return;

                            performer?.PerformFromScreen(screen =>
                                screen.Push(new LinkOsuLazerDirectoryScreen(osuStorage, dialogOverlay, game)));
                        },
                        Keywords = new[] { "folder", "storage", "link", "sync", "beatmaps", "skins", "osu" },
                    });
                }
            }
        }

        private partial class LinkOsuLazerDirectoryScreen : DirectorySelectScreen
        {
            private readonly OsuStorage osuStorage;
            private readonly IDialogOverlay dialogOverlay;
            private readonly OsuGame? game;

            public override LocalisableString HeaderText => @"Select your official osu!lazer data folder (containing client.realm)";

            protected override DirectoryInfo? InitialPath => getInitialDirectory();

            public LinkOsuLazerDirectoryScreen(OsuStorage osuStorage, IDialogOverlay dialogOverlay, OsuGame? game)
            {
                this.osuStorage = osuStorage;
                this.dialogOverlay = dialogOverlay;
                this.game = game;
            }

            protected override bool IsValidDirectory(DirectoryInfo? info) =>
                info != null && File.Exists(Path.Combine(info.FullName, OsuGameBase.CLIENT_DATABASE_FILENAME));

            protected override void OnSelection(DirectoryInfo directory)
            {
                string targetPath = directory.FullName;

                dialogOverlay.Push(new ConfirmDialog(
                    $"Link bang! to:\n{targetPath}?\n\nBeatmaps and skins will stay in sync, and bang! will use its own bang.ini so logins won't collide. Avoid running osu!lazer and bang! at the same time. The game will restart.",
                    () =>
                    {
                        seedBangIniFromGameIni(targetPath);
                        osuStorage.ChangeDataPath(targetPath);
                        game?.RestartAppWhenExited();
                        game?.AttemptExit();
                    }));
            }

            private DirectoryInfo? getInitialDirectory()
            {
                string[] candidates =
                {
                    osuStorage.CustomStoragePath ?? string.Empty,
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".var", "app", "sh.ppy.osu", "data", "osu"),
                    OperatingSystem.IsWindows()
                        ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "osu")
                        : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "osu"),
                };

                foreach (string candidate in candidates)
                {
                    if (!string.IsNullOrEmpty(candidate) && Directory.Exists(candidate))
                        return new DirectoryInfo(candidate);
                }

                return null;
            }

            private static void seedBangIniFromGameIni(string targetPath)
            {
                string gameIniPath = Path.Combine(targetPath, "game.ini");
                if (!File.Exists(gameIniPath))
                    return;

                try
                {
                    var filteredLines = File.ReadAllLines(gameIniPath)
                        .Where(line =>
                            !line.StartsWith("Token =", StringComparison.OrdinalIgnoreCase) &&
                            !line.StartsWith("Username =", StringComparison.OrdinalIgnoreCase) &&
                            !line.StartsWith("APIBaseUrl =", StringComparison.OrdinalIgnoreCase))
                        .ToArray();

                    foreach (string targetName in new[] { "bang.ini", "bang.dev.ini" })
                    {
                        string destPath = Path.Combine(targetPath, targetName);
                        if (!File.Exists(destPath))
                            File.WriteAllLines(destPath, filteredLines);
                    }
                }
                catch
                {
                    // Non-fatal: bang! will simply create a fresh config on next launch.
                }
            }
        }
    }
}
