// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Platform;
using osu.Game.Configuration;
using osu.Game.Database;
using osu.Game.IO;
using osu.Game.Localisation;
using osu.Game.Overlays.Dialog;
using osu.Game.Overlays.FirstRunSetup;
using osu.Game.Overlays.Notifications;
using osu.Game.Screens;
using osu.Game.Screens.Menu;

namespace osu.Game.Overlays
{
    [Cached]
    public partial class FirstRunSetupOverlay : WizardOverlay
    {
        [Resolved]
        private IPerformFromScreenRunner performer { get; set; } = null!;

        [Resolved]
        private INotificationOverlay notificationOverlay { get; set; } = null!;

        [Resolved]
        private OsuConfigManager config { get; set; } = null!;

        [Resolved]
        private IDialogOverlay? dialogOverlay { get; set; }

        [Resolved]
        private OsuGame? game { get; set; }

        [Resolved]
        private Storage storage { get; set; } = null!;

        private readonly Bindable<bool> showFirstRunSetup = new Bindable<bool>();
        private string initialApiBaseUrl = string.Empty;
        private string initialCustomStoragePath = string.Empty;

        public FirstRunSetupOverlay()
            : base(OverlayColourScheme.Purple)
        {
        }

        [BackgroundDependencyLoader(permitNulls: true)]
        private void load(LegacyImportManager? legacyImportManager)
        {
            AddStep<ScreenWelcome>();
            AddStep<ScreenUIScale>();
            AddStep<ScreenBeatmaps>();
            if (legacyImportManager?.SupportsImportFromStable == true)
                AddStep<ScreenImportFromStable>();
            AddStep<ScreenBehaviour>();
            AddStep<ScreenBang>();

            Header.Title = FirstRunSetupOverlayStrings.FirstRunSetupTitle;
            Header.Description = FirstRunSetupOverlayStrings.FirstRunSetupDescription;
        }

        protected override void LoadComplete()
        {
            base.LoadComplete();

            config.BindWith(OsuSetting.ShowFirstRunSetup, showFirstRunSetup);
            initialApiBaseUrl = config.Get<string>(OsuSetting.APIBaseUrl);
            initialCustomStoragePath = (storage as OsuStorage)?.CustomStoragePath ?? string.Empty;

            if (showFirstRunSetup.Value) Show();
        }

        public override void Show()
        {
            // if we are valid for display, only do so after reaching the main menu.
            performer.PerformFromScreen(screen =>
            {
                // Hides the toolbar for us.
                if (screen is MainMenu menu)
                    menu.ReturnToOsuLogo();

                base.Show();
            }, new[] { typeof(MainMenu) });
        }

        protected override void PopIn()
        {
            base.PopIn();

            initialApiBaseUrl = config.Get<string>(OsuSetting.APIBaseUrl);
            initialCustomStoragePath = (storage as OsuStorage)?.CustomStoragePath ?? string.Empty;
        }

        protected override void PopOut()
        {
            base.PopOut();

            if (CurrentStepIndex != null)
            {
                notificationOverlay.Post(new SimpleNotification
                {
                    Text = FirstRunSetupOverlayStrings.ClickToResumeFirstRunSetupAtAnyPoint,
                    Icon = FontAwesome.Solid.Redo,
                    Activated = () =>
                    {
                        Show();
                        return true;
                    },
                });
            }
        }

        protected override void ShowNextStep()
        {
            base.ShowNextStep();

            if (CurrentStepIndex == null)
            {
                showFirstRunSetup.Value = false;

                string currentApiBaseUrl = config.Get<string>(OsuSetting.APIBaseUrl);
                string currentCustomStoragePath = (storage as OsuStorage)?.CustomStoragePath ?? string.Empty;

                if (currentApiBaseUrl != initialApiBaseUrl || currentCustomStoragePath != initialCustomStoragePath)
                {
                    initialApiBaseUrl = currentApiBaseUrl;
                    initialCustomStoragePath = currentCustomStoragePath;
                    dialogOverlay?.Push(new ConfirmDialog("Some changes you made need a restart to get applied. The game will close. Please open it again.", () =>
                    {
                        game?.RestartAppWhenExited();
                        game?.AttemptExit();
                    }));
                }
            }
        }
    }
}
