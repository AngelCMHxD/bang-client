// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Collections.Generic;
using System.Linq;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.UserInterface;
using osu.Framework.Localisation;
using osu.Framework.Testing;
using osu.Game.Configuration;
using osu.Game.Graphics.UserInterfaceV2;
using osu.Game.Localisation;
using osu.Game.Overlays.Dialog;

namespace osu.Game.Overlays.Settings.Sections.Online
{
    public partial class ServerSettings : SettingsSubsection
    {
        protected override LocalisableString Header => OnlineSettingsStrings.ServerHeader;

        public override IEnumerable<LocalisableString> FilterTerms =>
            base.FilterTerms.Concat(new LocalisableString[] { SettingsItemV2.CLASSIC_DEFAULT_SEARCH_TERM });

        private FormTextBox baseUrlTextBox = null!;

        [BackgroundDependencyLoader(permitNulls: true)]
        private void load(OsuConfigManager config, IDialogOverlay? dialogOverlay, OsuGame? game, FirstRunSetupOverlay? firstRunSetup)
        {
            var configBaseUrl = config.GetBindable<string>(OsuSetting.APIBaseUrl);
            var baseUrl = new Bindable<string>(configBaseUrl.Default)
            {
                Value = configBaseUrl.Value,
            };

            Children = new Drawable[]
            {
                new SettingsItemV2(baseUrlTextBox = new FormTextBox
                {
                    Caption = OnlineSettingsStrings.BaseUrl,
                    HintText = string.Join(Environment.NewLine,
                        [
                            "This changes the server URL that the client will use.",
                            "Unless you want to connect to a different server, or you are self-hosting your own server, you should probably leave this as-is.",
                            "Changing this requires a restart."
                        ]),
                    Current = baseUrl,
                })
                {
                    ApplyClassicDefault = control => ((FormTextBox)control).Current.Value = config.GetBindable<string>(OsuSetting.APIBaseUrl).Default,
                },
            };

            void commitBaseUrl(string newUrl)
            {
                string currentUrl = config.Get<string>(OsuSetting.APIBaseUrl);
                if (newUrl == currentUrl)
                    return;

                if (firstRunSetup?.State.Value == Visibility.Visible)
                {
                    config.SetValue(OsuSetting.APIBaseUrl, newUrl);
                    return;
                }

                if (dialogOverlay == null)
                {
                    baseUrl.Value = currentUrl;
                    return;
                }

                dialogOverlay.Push(new ConfirmDialog(OnlineSettingsStrings.ChangeBaseUrlConfirmation, () =>
                {
                    config.SetValue(OsuSetting.APIBaseUrl, newUrl);
                    game?.RestartAppWhenExited();
                    game?.AttemptExit();
                }, () => baseUrl.Value = currentUrl));
            }

            baseUrlTextBox.OnCommit += (_, _) => commitBaseUrl(baseUrlTextBox.Current.Value);
            baseUrl.BindValueChanged(e =>
            {
                bool isEditing = baseUrlTextBox.HasFocus || baseUrlTextBox.ChildrenOfType<TextBox>().Any(t => t.HasFocus);
                if (!isEditing && e.NewValue == baseUrl.Default)
                    commitBaseUrl(e.NewValue);
            });
        }
    }
}
