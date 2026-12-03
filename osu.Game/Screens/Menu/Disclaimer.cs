// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

#nullable disable

using System.Linq;
using osu.Framework.Allocation;
using osu.Framework.Extensions.Color4Extensions;
using osu.Framework.Extensions.IEnumerableExtensions;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Graphics.Textures;
using osu.Framework.Screens;
using osu.Game.Graphics;
using osu.Game.Graphics.Containers;
using osuTK;
using osuTK.Graphics;

namespace osu.Game.Screens.Menu
{
    public partial class Disclaimer : StartupScreen
    {
        private Sprite icon;
        private Color4 iconColour;
        private LinkFlowContainer textFlow;
        private LinkFlowContainer footerFlow;
        private FillFlowContainer fill;

        private ITextPart osuTextPart;
        private ITextPart bangTextPart;

        private const float icon_y = -85;
        private const float icon_size = 42;

        private readonly OsuScreen nextScreen;

        public Disclaimer(OsuScreen nextScreen = null)
        {
            this.nextScreen = nextScreen;
            ValidForResume = false;
        }

        [BackgroundDependencyLoader]
        private void load(TextureStore textures, OsuColour colours)
        {
            Color4 bangPurple = Color4Extensions.FromHex(@"8866f0");
            iconColour = bangPurple;

            InternalChildren = new Drawable[]
            {
                icon = new Sprite
                {
                    Anchor = Anchor.Centre,
                    Origin = Anchor.Centre,
                    Texture = textures.Get(@"Menu/logo"),
                    Size = new Vector2(icon_size),
                    Y = icon_y,
                },
                fill = new FillFlowContainer
                {
                    RelativeSizeAxes = Axes.X,
                    AutoSizeAxes = Axes.Y,
                    Direction = FillDirection.Vertical,
                    Y = icon_y + 10,
                    Anchor = Anchor.Centre,
                    Origin = Anchor.TopCentre,
                    Children = new Drawable[]
                    {
                        textFlow = new LinkFlowContainer
                        {
                            Width = 680,
                            AutoSizeAxes = Axes.Y,
                            TextAnchor = Anchor.TopCentre,
                            Anchor = Anchor.TopCentre,
                            Origin = Anchor.TopCentre,
                            Spacing = new Vector2(0, 2),
                        },
                    }
                },
                footerFlow = new LinkFlowContainer
                {
                    RelativeSizeAxes = Axes.X,
                    AutoSizeAxes = Axes.Y,
                    TextAnchor = Anchor.BottomCentre,
                    Anchor = Anchor.BottomCentre,
                    Origin = Anchor.BottomCentre,
                    Padding = new MarginPadding(24),
                    Alpha = 0,
                    Spacing = new Vector2(0, 2),
                },
            };

            textFlow.AddText("this is ", t => t.Font = t.Font.With(Typeface.Torus, 30, FontWeight.Regular));

            osuTextPart = textFlow.AddText("osu!", t =>
            {
                t.Font = t.Font.With(Typeface.Torus, 30, FontWeight.Regular);
                t.Colour = colours.PinkLight;
            });

            bangTextPart = textFlow.AddText("bang!", t =>
            {
                t.Font = t.Font.With(Typeface.Torus, 30, FontWeight.Bold);
                t.Colour = bangPurple;
                t.Alpha = 0;
                t.Scale = new Vector2(0, 1);
            });

            static void formatRegular(SpriteText t) => t.Font = OsuFont.GetFont(size: 20, weight: FontWeight.Regular);

            textFlow.NewParagraph();
            textFlow.AddText("an unofficial community client & server based on ", formatRegular);
            textFlow.AddText("osu!", t =>
            {
                t.Font = t.Font.With(Typeface.Torus, 20, FontWeight.SemiBold);
                t.Colour = colours.Pink;
            });
            textFlow.AddText("lazer", t =>
            {
                t.Font = t.Font.With(Typeface.Torus, 20, FontWeight.SemiBold);
                t.Colour = colours.PinkLight;
            });
            textFlow.AddText(".", formatRegular);

            footerFlow.AddText("not affiliated with or endorsed by ppy Pty Ltd.", t =>
            {
                t.Font = OsuFont.GetFont(size: 16, weight: FontWeight.Regular);
                t.Colour = Color4.White.Opacity(0.7f);
            });
        }

        protected override void LoadComplete()
        {
            base.LoadComplete();
            if (nextScreen != null)
                LoadComponentAsync(nextScreen);
        }

        public override void OnEntering(ScreenTransitionEvent e)
        {
            base.OnEntering(e);

            icon.RotateTo(10);
            icon.FadeOut();
            icon.ScaleTo(0.5f);

            icon.Delay(500).FadeIn(500).ScaleTo(1, 500, Easing.OutQuint);

            using (BeginDelayedSequence(2000))
            {
                icon.FadeColour(iconColour, 200, Easing.OutQuint);
                icon.MoveToY(icon_y * 1.3f, 500, Easing.OutCirc)
                    .RotateTo(-360, 520, Easing.OutQuint)
                    .Then()
                    .MoveToY(icon_y, 160, Easing.InQuart)
                    .FadeColour(Color4.White, 160);

                using (BeginDelayedSequence(520 + 160))
                {
                    fill.MoveToOffset(new Vector2(0, 15), 160, Easing.OutQuart);
                    Schedule(() =>
                    {
                        osuTextPart.Drawables.ForEach(t =>
                        {
                            t.FadeOut(100);
                            t.ScaleTo(new Vector2(0, 1), 100, Easing.OutQuart);
                        });
                        bangTextPart.Drawables.ForEach(t =>
                        {
                            t.FadeIn(150);
                            t.ScaleTo(Vector2.One, 200, Easing.OutBack);
                        });
                    });
                }
            }

            footerFlow.FadeOut().Delay(1200).FadeIn(500);

            var bangDrawables = bangTextPart.Drawables.ToHashSet();
            double delay = 500;
            foreach (var c in textFlow.Children)
            {
                if (bangDrawables.Contains(c))
                    continue;

                c.FadeTo(0.001f).Delay(delay += 20).FadeIn(500);
            }

            this
                .FadeInFromZero(500)
                .Then(5000)
                .FadeOut(250)
                .ScaleTo(0.9f, 250, Easing.InQuint)
                .Finally(_ =>
                {
                    if (nextScreen != null)
                        this.Push(nextScreen);
                });
        }
    }
}
