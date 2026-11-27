using System.Drawing;

using WarpClock.Abstractions;
using WarpClock.Themes.Builtin;

namespace WarpClock.Tests;

public sealed class ChristmasThemeTests
{
    [Fact]
    public void ConveyorKeepsFourTimeTreesAndHighlightsExactCurrentSecondWhileMoving()
    {
        ChristmasConveyorTheme theme = new();
        ChristmasConveyorAnimator animator = new(new Random(42));
        TickContext context = new(theme.CreateElements());
        animator.Initialize(context);
        PointF before = context.GetParameters(ClockElementId.CustomElement(0)).AnchorOffset;
        Advance(animator, context, 18f);

        ClockElementParameters[] trees = GetTrees(context);
        ChristmasTreePresentation[] presentations = trees
            .Select(tree => Assert.IsType<ChristmasTreePresentation>(tree.Tag)).ToArray();
        Assert.Equal(9, presentations.Count(tree => tree.TimeDigit < 0));
        Assert.Equal(context.Time.Now.ToString("HHmm"), string.Concat(presentations
            .Where(tree => tree.TimeDigit >= 0).OrderBy(tree => tree.TimeDigit)
            .Select(tree => ChristmasConveyorTheme.GetTreeLabel(context.Time, tree))));
        Assert.Equal(context.Time.Now.Second.ToString("D2"),
            ChristmasConveyorTheme.GetTreeLabel(context.Time, Assert.Single(presentations, tree => tree.Highlighted)));
        Assert.NotEqual(before, trees[0].AnchorOffset);
        Assert.DoesNotContain(theme.CreateElements(), element => element.IsHand);

        float firstSpeed = animator.BeltPosition / 18f;
        float position = animator.BeltPosition;
        Advance(animator, context, 10f);
        Assert.True(MathF.Abs(firstSpeed - (animator.BeltPosition - position) / 10f) > 0.01f);
    }

    [Fact]
    public void ConveyorMotionIsFrameRateIndependentAndDoesNotRestartWhenDisplayedTimeChanges()
    {
        ChristmasConveyorTheme theme = new();
        ChristmasConveyorAnimator fast = new(new Random(4));
        ChristmasConveyorAnimator slow = new(new Random(4));
        TickContext fastContext = new(theme.CreateElements());
        TickContext slowContext = new(theme.CreateElements());
        Advance(fast, fastContext, 2f, 0.01f);
        Advance(slow, slowContext, 2f, 0.1f);
        Assert.Equal(fast.BeltPosition, slow.BeltPosition, 4);

        float before = fast.BeltPosition;
        fastContext.Time = TimeAt(new DateTime(2026, 12, 25, 0, 0, 17));
        Advance(fast, fastContext, 0.1f, 0.1f);
        Assert.True(fast.BeltPosition > before);
        ChristmasTreePresentation[] trees = GetTrees(fastContext)
            .Select(tree => Assert.IsType<ChristmasTreePresentation>(tree.Tag)).ToArray();
        Assert.Equal("17", ChristmasConveyorTheme.GetTreeLabel(fastContext.Time, Assert.Single(trees, tree => tree.Highlighted)));
        Assert.Equal("0000", string.Concat(trees.Where(tree => tree.TimeDigit >= 0).OrderBy(tree => tree.TimeDigit)
            .Select(tree => ChristmasConveyorTheme.GetTreeLabel(fastContext.Time, tree))));
    }

    [Fact]
    public void SameConveyorTreesGrowIntoTheTopRowAndReturnToTheDialWithoutDisappearing()
    {
        ChristmasConveyorTheme theme = new();
        ChristmasConveyorAnimator animator = new(new Random(42));
        TickContext context = new(theme.CreateElements());
        animator.Initialize(context);
        ClockElementParameters lastDialTree = context.GetParameters(ClockElementId.CustomElement(8));
        ClockElementParameters firstTopTree = context.GetParameters(ClockElementId.CustomElement(9));
        float smallScale = lastDialTree.Scale;
        PointF topBefore = firstTopTree.AnchorOffset;
        Advance(animator, context, 3f);
        Assert.True(lastDialTree.Scale > smallScale);
        Assert.True(lastDialTree.Scale < firstTopTree.Scale);
        Assert.NotEqual(topBefore, firstTopTree.AnchorOffset);
        Assert.All(GetTrees(context), tree => Assert.True(tree.Visible));

        bool enteredTop = false;
        bool returnedToDial = false;
        for (int i = 0; i < 400 && !returnedToDial; i++)
        {
            Advance(animator, context, 1f);
            ClockElementParameters carrier = context.GetParameters(ClockElementId.CustomElement(0));
            ChristmasTreePresentation presentation = Assert.IsType<ChristmasTreePresentation>(carrier.Tag);
            enteredTop |= presentation.TimeDigit >= 0;
            returnedToDial = enteredTop && presentation.TimeDigit < 0 && carrier.Scale <= smallScale + 0.01f;
            ClockElementParameters[] timeTrees = GetTrees(context)
                .Where(tree => ((ChristmasTreePresentation)tree.Tag!).TimeDigit >= 0)
                .OrderBy(tree => tree.AnchorOffset.X).ToArray();
            Assert.Equal(4, timeTrees.Length);
            Assert.Equal(context.Time.Now.ToString("HHmm"), string.Concat(timeTrees.Select(tree =>
                ChristmasConveyorTheme.GetTreeLabel(context.Time, (ChristmasTreePresentation)tree.Tag!))));
        }

        Assert.True(enteredTop);
        Assert.True(returnedToDial);
        Assert.True(context.GetParameters(ClockElementId.CustomElement(0)).Scale <= smallScale + 0.01f);
    }

    [Fact]
    public void ConveyorSmoothlyChangesSizeAndOrientationAtTheTopAndClosesItsLoop()
    {
        ChristmasConveyorPose dial = ChristmasConveyorTheme.SampleConveyor(8f);
        ChristmasConveyorPose entering = ChristmasConveyorTheme.SampleConveyor(8.5f);
        ChristmasConveyorPose top = ChristmasConveyorTheme.SampleConveyor(9f);
        Assert.InRange(entering.Scale, dial.Scale + 0.01f, top.Scale - 0.01f);
        Assert.InRange(entering.Position.Y, top.Position.Y + 1f, dial.Position.Y - 1f);
        Assert.InRange(entering.Rotation, 300.01f, 359.99f);
        Assert.Equal(0f, top.Rotation);
        ChristmasConveyorPose leaving = ChristmasConveyorTheme.SampleConveyor(12.5f);
        Assert.InRange(leaving.Scale, dial.Scale + 0.01f, top.Scale - 0.01f);
        ChristmasConveyorPose beforeWrap = ChristmasConveyorTheme.SampleConveyor(12.999f);
        ChristmasConveyorPose afterWrap = ChristmasConveyorTheme.SampleConveyor(0f);
        Assert.True(MathF.Abs(beforeWrap.Position.X - afterWrap.Position.X) < 1f);
        Assert.True(MathF.Abs(beforeWrap.Position.Y - afterWrap.Position.Y) < 1f);
    }

    [Fact]
    public void SantaDeliversIndependentSignsThatFallAndAreDeliveredAgainElsewhere()
    {
        ChristmasConveyorTheme theme = new();
        ChristmasConveyorAnimator animator = new(new Random(3));
        TickContext context = new(theme.CreateElements());
        animator.Initialize(context);
        Assert.False(context.GetParameters(ClockElementId.Day).Visible);
        Advance(animator, context, 10f);
        Assert.True(context.GetParameters(ClockElementId.Day).Visible);
        Assert.True(context.GetParameters(ClockElementId.Weekday).Visible);
        PointF firstLanding = context.GetParameters(ClockElementId.Day).AnchorOffset;

        bool fellIndependently = false;
        for (int i = 0; i < 110; i++)
        {
            Advance(animator, context, 1f);
            bool weekdayVisible = context.GetParameters(ClockElementId.Weekday).Visible;
            bool dayVisible = context.GetParameters(ClockElementId.Day).Visible;
            fellIndependently |= !weekdayVisible && dayVisible;
            if (!weekdayVisible && !dayVisible)
            {
                break;
            }
        }

        Assert.True(fellIndependently);
        Assert.False(context.GetParameters(ClockElementId.Day).Visible);
        bool redelivered = false;
        for (int i = 0; i < 180; i++)
        {
            Advance(animator, context, 1f);
            if (context.GetParameters(ClockElementId.Day).Visible)
            {
                Advance(animator, context, 2f);
                redelivered = true;
                break;
            }
        }

        Assert.True(redelivered);
        Assert.NotEqual(firstLanding, context.GetParameters(ClockElementId.Day).AnchorOffset);
    }

    [Fact]
    public void ScatterChristmasSurprisesIncludeBothHandsHatsFacesAndRespectSeasonAndSwitch()
    {
        ScatterTheme theme = new() { PeriodicNumeralReunions = false };
        IThemeAnimator animator = theme.CreateAnimator(new Random(7));
        TickContext context = new(theme.CreateElements());
        HashSet<ChristmasHandStyle> styles = [];
        HashSet<bool> faces = [];
        bool hats = false;
        bool flying = false;
        for (int i = 0; i < 600; i++)
        {
            Advance(animator, context, 1f);
            styles.Add(Assert.IsType<ChristmasHandStyle>(context.GetParameters(ClockElementId.HourHand).Tag));
            if (context.GetParameters(ClockElementId.Face).Tag is ChristmasFaceVisit { Opacity: > 0f } face)
            {
                faces.Add(face.Reindeer);
            }

            hats |= Enumerable.Range(0, 12).Any(n => context.GetParameters(ClockElementId.HourMarker(n)).Tag is true);
            flying |= context.GetParameters(ChristmasFlight.ElementId).Visible;
        }

        Assert.Contains(ChristmasHandStyle.Candle, styles);
        Assert.Contains(ChristmasHandStyle.CandyCane, styles);
        Assert.Equal(2, faces.Count);
        Assert.True(hats);
        Assert.True(flying);

        context.Time = TimeAt(new DateTime(2026, 12, 28, 12, 0, 0));
        animator.OnTick(context);
        Assert.Equal(ChristmasHandStyle.Plain, context.GetParameters(ClockElementId.HourHand).Tag);
        Assert.False(context.GetParameters(ChristmasFlight.ElementId).Visible);
        Assert.All(Enumerable.Range(0, 12), n => Assert.Equal(false, context.GetParameters(ClockElementId.HourMarker(n)).Tag));

        theme.ChristmasSurprises = false;
        animator = theme.CreateAnimator(new Random(7));
        context.Time = TimeAt(new DateTime(2026, 12, 25, 12, 0, 0));
        Advance(animator, context, 120f);
        Assert.Equal(ChristmasHandStyle.Plain, context.GetParameters(ClockElementId.HourHand).Tag);
        Assert.False(context.GetParameters(ChristmasFlight.ElementId).Visible);
    }

    [Fact]
    public void ScatterSleighCannotReturnForTenMinutesAfterLeaving()
    {
        TickContext context = new([ChristmasFlight.CreateDescriptor()]);
        ChristmasFlight flight = new(new Random(5));
        flight.Tick(context, 1f, true, true, 600f);
        Assert.True(flight.Active);
        float initialScale = context.GetParameters(ChristmasFlight.ElementId).Scale;
        flight.Tick(context, 15f, true, true, 600f);
        Assert.True(context.GetParameters(ChristmasFlight.ElementId).Scale > initialScale * 10f);
        flight.Tick(context, 2f, true, true, 600f);
        Assert.False(flight.Active);
        for (int i = 0; i < 599; i++)
        {
            flight.Tick(context, 1f, true, true, 600f);
            Assert.False(flight.Active);
        }

        for (int i = 0; i < 121 && !flight.Active; i++)
        {
            flight.Tick(context, 1f, true, true, 600f);
        }

        Assert.True(flight.Active);
    }

    [Fact]
    public void ScatterVariantChangeDoesNotRestartSantasCooldown()
    {
        ScatterTheme theme = new() { PeriodicNumeralReunions = false };
        IThemeAnimator animator = theme.CreateAnimator();
        TickContext context = new(theme.CreateElements());
        bool arrived = false;
        for (int i = 0; i < 100 && !arrived; i++)
        {
            Advance(animator, context, 1f);
            arrived = context.GetParameters(ChristmasFlight.ElementId).Visible;
        }

        Assert.True(arrived);
        animator = theme.ResolveVariant(ClockThemeVariantKind.Night).CreateAnimator()!;
        for (int i = 0; i < 599; i++)
        {
            Advance(animator, context, 1f);
            Assert.False(context.GetParameters(ChristmasFlight.ElementId).Visible);
        }
    }

    private static ClockElementParameters[] GetTrees(TickContext context)
        => Enumerable.Range(0, ChristmasConveyorTheme.TreeCount)
            .Select(i => context.GetParameters(ClockElementId.CustomElement(i))).ToArray();

    private static void Advance(IThemeAnimator animator, TickContext context, float seconds, float step = 0.1f)
    {
        for (int i = 0; i < (int)MathF.Round(seconds / step); i++)
        {
            context.FrameDelta = TimeSpan.FromSeconds(step);
            context.Time = TimeAt(context.Time.Now.AddSeconds(step));
            animator.OnTick(context);
        }
    }

    private static ClockTimeSnapshot TimeAt(DateTime now) => new()
    {
        Now = now,
        HourAngle = (now.Hour % 12 + now.Minute / 60f + now.Second / 3600f) * 30f,
        MinuteAngle = (now.Minute + now.Second / 60f) * 6f,
        SecondAngle = (now.Second + now.Millisecond / 1000f) * 6f,
        SubSecondAngle = now.Millisecond * 0.36f,
    };

    private sealed class TickContext(IReadOnlyList<ClockElementDescriptor> elements) : IClockTickContext
    {
        private readonly Dictionary<ClockElementId, ClockElementParameters> _parameters = [];
        public ClockTimeSnapshot Time { get; set; } = TimeAt(new DateTime(2026, 12, 25, 17, 43, 12));
        public TimeSpan FrameDelta { get; set; }
        public IReadOnlyList<ClockElementDescriptor> Elements { get; } = elements;
        public SizeF SurfaceSize => new(1600, 1000);
        public float FaceRotationDegrees { get; set; }
        public ClockElementParameters GetParameters(ClockElementId id)
        {
            if (!_parameters.TryGetValue(id, out ClockElementParameters? parameters))
            {
                _parameters[id] = parameters = new();
            }

            return parameters;
        }
    }
}
