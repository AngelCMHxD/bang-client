// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Graphics.Textures;
using osu.Framework.Localisation;
using osu.Game.Configuration;
using osu.Game.Graphics.UserInterfaceV2;
using osu.Game.Localisation;
using osu.Game.Overlays.Settings.Sections.Online;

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
    }
}
