using WarpClock.Abstractions;

namespace WarpClock.Engine;

/// <summary>
///  Maps authoritative time to the nearest magnetic numeral, while preserving
///  the selected hand motion in the signed compensation.
/// </summary>
internal readonly record struct MagneticNumeralPosition(int NumeralIndex, float CompensationDegrees)
{
    public static MagneticNumeralPosition Resolve(
        ClockHandKind hand,
        ClockTimeSnapshot time,
        ClockHandMotion motion = ClockHandMotion.Sweep,
        float glideDurationSeconds = 0.5f)
    {
        ClockMagneticNumeralTarget target = ClockMagneticNumeralTarget.Resolve(hand, time);
        float continuousAngle = ClockMath.Normalize360(target.NumeralIndex * 30f + target.CompensationDegrees);
        float motionAngle = HandPointingSolver.RadialTargetAngle(
            time,
            hand,
            motion,
            glideDurationSeconds);
        return new MagneticNumeralPosition(
            target.NumeralIndex,
            target.CompensationDegrees + ClockMath.ShortestDelta(continuousAngle, motionAngle));
    }
}
