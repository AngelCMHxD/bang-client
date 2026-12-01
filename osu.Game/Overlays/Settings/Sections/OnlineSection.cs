// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Collections.Generic;
using System.Linq;
using osu.Framework;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Localisation;
using osu.Game.Graphics;
using osu.Game.Localisation;
using osu.Game.Overlays.Settings.Sections.Online;

namespace osu.Game.Overlays.Settings.Sections
{
    public partial class OnlineSection : SettingsSection
    {
        public override LocalisableString Header => OnlineSettingsStrings.OnlineSectionHeader;

        public override IEnumerable<LocalisableString> FilterTerms =>
            base.FilterTerms.Concat(new LocalisableString[] { SettingsItemV2.CLASSIC_DEFAULT_SEARCH_TERM });

        public override Drawable CreateIcon() => new SpriteIcon
        {
            Icon = OsuIcon.Online
        };

        public OnlineSection()
        {
            Children = new Drawable[]
            {
                new ServerSettings(),
                new ContentDownloadSettings(),
                new AlertsAndPrivacySettings(),
            };

            if (RuntimeInfo.IsDesktop)
                Add(new IntegrationSettings());
        }
    }
}
