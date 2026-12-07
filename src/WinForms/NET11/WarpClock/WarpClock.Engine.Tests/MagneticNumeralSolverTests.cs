using System.Drawing;

using WarpClock.Abstractions;

namespace WarpClock.Engine.Tests;

public sealed class MagneticNumeralSolverTests
{
    [Theory]
    [InlineData(ClockHandKind.Hour, 2, 29, 59, 999, 2)]
    [InlineData(ClockHandKind.Hour, 2, 30, 0, 0, 3)]
    [InlineData(ClockHandKind.Minute, 2, 12, 29, 999, 2)]
    [InlineData(ClockHandKind.Minute, 2, 12, 30, 0, 3)]
    [InlineData(ClockHandKind.Second, 2, 12, 12, 499, 2)]
    [InlineData(ClockHandKind.Second, 2, 12, 12, 500, 3)]
    [InlineData(ClockHandKind.Hour, 23, 29, 59, 999, 11)]
    [InlineData(ClockHandKind.Hour, 23, 30, 0, 0, 0)]
    [InlineData(ClockHandKind.Minute, 2, 57, 29, 999, 11)]
    [InlineData(ClockHandKind.Minute, 2, 57, 30, 0, 0)]
    [InlineData(ClockHandKind.Second, 2, 12, 57, 499, 11)]
    [InlineData(ClockHandKind.Second, 2, 12, 57, 500, 0)]
    public void MagneticTargetSwitchesAtTheAuthoritativeMidpoint(
        ClockHandKind hand, int hour, int minute, int second, int millisecond, int expectedNumeral)
    {
        MagneticNumeralPosition target = MagneticNumeralPosition.Resolve(
            hand, CreateTime(hour, minute, second, millisecond));

        Assert.Equal(expectedNumeral, target.NumeralIndex);
    }

    [Theory]
    [InlineData(ClockHandKind.Hour, 20, 9, 0, 8, 4.5f)]
    [InlineData(ClockHandKind.Minute, 20, 9, 0, 2, -6f)]
    [InlineData(ClockHandKind.Minute, 20, 10, 0, 2, 0f)]
    [InlineData(ClockHandKind.Second, 20, 9, 4, 1, -6f)]
    [InlineData(ClockHandKind.Second, 20, 9, 5, 1, 0f)]
    [InlineData(ClockHandKind.Second, 20, 9, 59, 0, -6f)]
    public void MagneticPosition_UsesNearestNumeralAndSignedCompensation(
        ClockHandKind hand,
        int hour,
        int minute,
        int second,
        int expectedNumeral,
        float expectedCompensation)
    {
        MagneticNumeralPosition actual = MagneticNumeralPosition.Resolve(
            hand,
            CreateTime(hour, minute, second));

        Assert.Equal(expectedNumeral, actual.NumeralIndex);
        Assert.Equal(expectedCompensation, actual.CompensationDegrees, 3);
    }

    [Theory]
    [InlineData(ClockHandKind.Hour, 20, 9, 30, 244.75f)]
    [InlineData(ClockHandKind.Minute, 20, 9, 30, 57f)]
    [InlineData(ClockHandKind.Second, 20, 9, 59, 354f)]
    public void RadialNumerals_ReproduceAuthoritativeAngles(
        ClockHandKind hand,
        int hour,
        int minute,
        int second,
        float expectedAngle)
    {
        MagneticNumeralSolver solver = new();
        PointF[] anchors = CreateAnchors(index => index * 30f);

        float? actual = Solve(solver, hand, CreateTime(hour, minute, second), anchors);

        Assert.NotNull(actual);
        Assert.Equal(expectedAngle, actual.Value, 3);
    }

    [Fact]
    public void MinuteHand_UsesOnlyCurrentScatteredNumeral()
    {
        MagneticNumeralSolver solver = new();
        PointF[] anchors = CreateAnchors(index => index switch
        {
            1 => 100f,
            2 => 280f,
            _ => index * 30f,
        });

        float? actual = Solve(solver, ClockHandKind.Minute, CreateTime(20, 6, 0), anchors);

        Assert.NotNull(actual);
        Assert.Equal(106f, actual.Value, 3);

        anchors[2] = ClockMath.PointOnDial(PointF.Empty, 100f, 10f);
        float? afterLaterNumeralMoved = Solve(
            solver,
            ClockHandKind.Minute,
            CreateTime(20, 6, 0),
            anchors);

        Assert.Equal(actual.Value, afterLaterNumeralMoved!.Value, 3);
    }

    [Fact]
    public void CurrentNumeralMovement_IsTrackedWithCompensation()
    {
        MagneticNumeralSolver solver = new();
        PointF[] anchors = CreateAnchors(index => index * 30f);

        Solve(solver, ClockHandKind.Minute, CreateTime(20, 6, 0), anchors);
        anchors[1] = ClockMath.PointOnDial(PointF.Empty, 100f, 80f);

        float? actual = Solve(solver, ClockHandKind.Minute, CreateTime(20, 6, 0), anchors);

        Assert.Equal(86f, actual!.Value, 3);
    }

    [Theory]
    [InlineData(ClockHandKind.Hour, 2, 30, 0, 0, 95f)]
    [InlineData(ClockHandKind.Minute, 2, 12, 30, 0, 95f)]
    [InlineData(ClockHandKind.Second, 2, 12, 12, 500, 94.994f)]
    public void MidpointSwitchesToOnlyTheNewScatteredAnchor(
        ClockHandKind hand, int hour, int minute, int second, int millisecond, float expectedBefore)
    {
        MagneticNumeralSolver solver = new();
        PointF[] anchors = CreateAnchors(index => index switch { 2 => 80f, 3 => 230f, _ => index * 30f });
        ClockTimeSnapshot midpoint = CreateTime(hour, minute, second, millisecond);
        DateTime before = midpoint.Now.AddMilliseconds(-1);
        float? beforeAngle = Solve(solver, hand, CreateTime(before.Hour, before.Minute, before.Second, before.Millisecond), anchors);
        Assert.Equal(expectedBefore, beforeAngle!.Value, 3);
        Assert.Equal(215f, Solve(solver, hand, midpoint, anchors)!.Value, 3);

        anchors[2] = ClockMath.PointOnDial(PointF.Empty, 100f, 10f);
        Assert.Equal(215f, Solve(solver, hand, midpoint, anchors)!.Value, 3);
        anchors[3] = ClockMath.PointOnDial(PointF.Empty, 100f, 270f);
        Assert.Equal(255f, Solve(solver, hand, midpoint, anchors)!.Value, 3);
    }

    [Theory]
    [InlineData(ClockHandKind.Hour, 2, 30, 0, 0, ClockHandMotion.Crawling)]
    [InlineData(ClockHandKind.Minute, 2, 12, 30, 0, ClockHandMotion.Crawling)]
    [InlineData(ClockHandKind.Second, 2, 12, 12, 500, ClockHandMotion.Crawling)]
    [InlineData(ClockHandKind.Second, 2, 12, 12, 500, ClockHandMotion.Tick)]
    [InlineData(ClockHandKind.Second, 2, 12, 12, 500, ClockHandMotion.FastTick)]
    public void MidpointSelectionDoesNotWaitForMotionButPreservesItsRadialAngle(
        ClockHandKind hand, int hour, int minute, int second, int millisecond, ClockHandMotion motion)
    {
        ClockTimeSnapshot time = CreateTime(hour, minute, second, millisecond);
        Assert.Equal(3, MagneticNumeralPosition.Resolve(hand, time, motion).NumeralIndex);
        MagneticNumeralSolver solver = new();
        PointF[] anchors = CreateAnchors(index => index * 30f);
        Assert.Equal(HandPointingSolver.RadialTargetAngle(time, hand, motion),
            Solve(solver, hand, time, anchors, motion: motion)!.Value, 3);
    }

    [Fact]
    public void InvisibleWraparoundTargetKeepsLastAnchorUntilItBecomesTargetable()
    {
        MagneticNumeralSolver solver = new();
        PointF[] anchors = CreateAnchors(index => index switch { 11 => 100f, 0 => 210f, _ => index * 30f });
        ClockNumeralVisibility[] visibility = VisibleNumerals();
        Solve(solver, ClockHandKind.Second, CreateTime(2, 12, 55), anchors, visibility);
        visibility[0] = ClockNumeralVisibility.Invisible;
        Assert.Equal(115f, Solve(solver, ClockHandKind.Second, CreateTime(2, 12, 57, 500), anchors, visibility)!.Value, 3);
        visibility[0] = ClockNumeralVisibility.Transparent;
        Assert.Equal(195f, Solve(solver, ClockHandKind.Second, CreateTime(2, 12, 57, 500), anchors, visibility)!.Value, 3);
    }

    [Fact]
    public void InvisibleCurrentNumeral_HoldsLastAnchorAndKeepsAdvancing()
    {
        MagneticNumeralSolver solver = new();
        PointF[] anchors = CreateAnchors(index => index * 30f);
        ClockNumeralVisibility[] visibility = VisibleNumerals();

        Solve(solver, ClockHandKind.Minute, CreateTime(20, 5, 0), anchors, visibility);
        visibility[2] = ClockNumeralVisibility.Invisible;

        float? actual = Solve(
            solver,
            ClockHandKind.Minute,
            CreateTime(20, 10, 0),
            anchors,
            visibility);

        Assert.Equal(60f, actual!.Value, 3);
    }

    [Fact]
    public void NoValidNumeral_ReturnsNoMagneticTarget()
    {
        MagneticNumeralSolver solver = new();
        PointF[] anchors = CreateAnchors(index => index * 30f);
        ClockNumeralVisibility[] visibility =
            Enumerable.Repeat(ClockNumeralVisibility.Invisible, 12).ToArray();

        float? actual = Solve(
            solver,
            ClockHandKind.Second,
            CreateTime(20, 9, 17),
            anchors,
            visibility);

        Assert.Null(actual);
    }

    [Fact]
    public void TransparentNumeral_RemainsTargetable()
    {
        MagneticNumeralSolver solver = new();
        PointF[] anchors = CreateAnchors(index => index * 30f);
        ClockNumeralVisibility[] visibility = VisibleNumerals();
        visibility[1] = ClockNumeralVisibility.Transparent;

        float? actual = Solve(
            solver,
            ClockHandKind.Second,
            CreateTime(20, 9, 5),
            anchors,
            visibility);

        Assert.Equal(30f, actual!.Value, 3);
    }

    [Theory]
    [InlineData(ClockHandMotion.Tick, 12f)]
    [InlineData(ClockHandMotion.FastTick, 12f)]
    [InlineData(ClockHandMotion.Crawling, 6.192f)]
    [InlineData(ClockHandMotion.Sweep, 12.6f)]
    public void MagneticSecondHandPreservesSelectedMotion(
        ClockHandMotion motion,
        float expectedAngle)
    {
        MagneticNumeralSolver solver = new();
        PointF[] anchors = CreateAnchors(index => index * 30f);

        float? actual = Solve(
            solver,
            ClockHandKind.Second,
            CreateTime(20, 9, 2, 100),
            anchors,
            motion: motion);

        Assert.Equal(expectedAngle, actual!.Value, 3);
    }

    private static float? Solve(
        MagneticNumeralSolver solver,
        ClockHandKind hand,
        ClockTimeSnapshot time,
        PointF[] anchors,
        ClockNumeralVisibility[]? visibility = null,
        ClockHandMotion motion = ClockHandMotion.Sweep)
        => solver.Solve(
            hand,
            PointF.Empty,
            time,
            motion,
            0.5f,
            index => (visibility ?? VisibleNumerals())[index],
            index => anchors[index]);

    private static PointF[] CreateAnchors(Func<int, float> angleOf)
        => Enumerable.Range(0, 12)
            .Select(index => ClockMath.PointOnDial(PointF.Empty, 100f, angleOf(index)))
            .ToArray();

    private static ClockNumeralVisibility[] VisibleNumerals()
        => Enumerable.Repeat(ClockNumeralVisibility.Visible, 12).ToArray();

    private static ClockTimeSnapshot CreateTime(
        int hour,
        int minute,
        int second,
        int millisecond = 0)
    {
        DateTime now = new(2026, 8, 19, hour, minute, second, millisecond, DateTimeKind.Unspecified);
        float fractionalSecond = second + (millisecond / 1000f);
        float fractionalMinute = minute + (fractionalSecond / 60f);
        float fractionalHour = (hour % 12) + (fractionalMinute / 60f);

        return new ClockTimeSnapshot
        {
            Now = now,
            HourAngle = fractionalHour * 30f,
            MinuteAngle = fractionalMinute * 6f,
            SecondAngle = fractionalSecond * 6f,
            SubSecondAngle = (millisecond / 1000f) * 360f,
        };
    }
}
