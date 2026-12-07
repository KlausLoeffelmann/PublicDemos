namespace WarpClock.Abstractions;

/// <summary>
///  The nearest magnetic numeral and the signed authoritative angle relative to it.
/// </summary>
public readonly record struct ClockMagneticNumeralTarget(int NumeralIndex, float CompensationDegrees)
{
    /// <summary>
    ///  Selects the later numeral at the exact halfway point. Uses displayed-time ticks
    ///  so target selection is independent of hand animation and floating-point rounding.
    /// </summary>
    public static ClockMagneticNumeralTarget Resolve(ClockHandKind hand, ClockTimeSnapshot time)
    {
        long periodTicks = hand switch
        {
            ClockHandKind.Hour => TimeSpan.TicksPerHour * 12,
            ClockHandKind.Minute => TimeSpan.TicksPerHour,
            ClockHandKind.Second => TimeSpan.TicksPerMinute,
            _ => throw new ArgumentOutOfRangeException(nameof(hand), hand, "Only hour, minute, and second hands can target magnetic numerals."),
        };
        long ticksPerNumeral = periodTicks / 12;
        long elapsed = time.Now.TimeOfDay.Ticks % periodTicks;
        long nearest = (elapsed + ticksPerNumeral / 2) / ticksPerNumeral;
        float compensation = (float)((elapsed - nearest * ticksPerNumeral) * 30d / ticksPerNumeral);
        return new((int)(nearest % 12), compensation);
    }
}
