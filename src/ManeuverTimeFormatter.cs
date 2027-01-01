using System.Collections.Generic;
using System.Globalization;
using static System.String;

namespace Astrogation
{
    /// <summary>
    /// Formats and parses editable Kerbin-relative durations used by maneuver node time controls.
    /// KSP keeps seconds, minutes, and hours Earth-like, while Kerbin days are six hours and
    /// Kerbin years are 426 Kerbin days.
    /// </summary>
    internal static class ManeuverTimeFormatter
    {
        private static readonly double MaxGameTimeSeconds = System.TimeSpan.MaxValue.TotalSeconds;
        
        private const double SecondsPerKerbinDay = 21600;
        private const double KerbinDaysPerYear = 426;
        private const double KerbinMonthsPerYear = 12;
        private const double SecondsPerKerbinYear = KerbinDaysPerYear * SecondsPerKerbinDay;
        private const double SecondsPerKerbinMonth = SecondsPerKerbinYear / KerbinMonthsPerYear;

        public static string FormatGameTime(double totalSeconds)
        {
            var roundedSeconds = System.Math.Max(0, System.Math.Round(totalSeconds));
            var years = (long)(roundedSeconds / SecondsPerKerbinYear);
            var remainingAfterYears = roundedSeconds - years * SecondsPerKerbinYear;
            var days = (long)(remainingAfterYears / SecondsPerKerbinDay);
            var remainingSeconds = remainingAfterYears - days * SecondsPerKerbinDay;
            var time = System.TimeSpan.FromSeconds(remainingSeconds);

            if (years > 0)
            {
                return Format("{0}y {1}d {2:00}:{3:00}:{4:00}", years, days, time.Hours, time.Minutes, time.Seconds);
            }

            if (days > 0)
            {
                return Format("{0}d {1:00}:{2:00}:{3:00}", days, time.Hours, time.Minutes, time.Seconds);
            }

            return Format("{0:00}:{1:00}:{2:00}", time.Hours, time.Minutes, time.Seconds);
        }

        public static double? TryParseGameTime(string value)
        {
            if (TryParseNumber(value) is { } seconds)
            {
                return IsValidGameTime(seconds) ? seconds : null;
            }

            var normalized = value.Trim().ToLowerInvariant();
            if (TryParseDurationUnits(value) is { } durationSeconds)
            {
                return durationSeconds;
            }

            if (TryParseFormattedGameTime(normalized) is { } formattedSeconds)
            {
                return formattedSeconds;
            }

            return null;
        }

        public static double? TryParseGameTimeStep(string value)
        {
            var seconds = TryParseDurationUnits(value) ?? TryParsePositiveNumber(value);
            return seconds.HasValue && IsValidGameTime(seconds.Value) ? seconds : null;
        }

        public static double? TryParseNumber(string value)
        {
            var parsedSuccessfully =
                double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed) ||
                double.TryParse(value, NumberStyles.Float, CultureInfo.CurrentCulture, out parsed);
            return parsedSuccessfully && IsFinite(parsed) ? parsed : null;
        }

        public static double? TryParsePositiveNumber(string value)
        {
            return TryParseNumber(value) is { } parsed && parsed > 0 ? parsed : null;
        }

        public static double? TryParseBurnComponent(string value)
        {
            return TryParseNumber(value) is { } parsed && System.Math.Abs(parsed) <= float.MaxValue
                ? parsed
                : null;
        }

        public static bool IsFinite(double value)
        {
            return !double.IsNaN(value) && !double.IsInfinity(value);
        }

        private static bool IsValidGameTime(double value)
        {
            return IsFinite(value) && value >= 0 && value <= MaxGameTimeSeconds;
        }

        public static string FormatStepValue(double value)
        {
            return value.ToString("0.##", CultureInfo.InvariantCulture);
        }

        private static double? TryParseFormattedGameTime(string value)
        {
            var remaining = value.Trim();
            var years = 0L;
            var days = 0L;

            if (TryConsumeWholeNumberUnit(ref remaining, 'y', out var parsedYears))
            {
                years = parsedYears;
            }

            if (TryConsumeWholeNumberUnit(ref remaining, 'd', out var parsedDays))
            {
                days = parsedDays;
            }

            if (TryParseStrictClockTime(remaining) is not { } timeSeconds)
            {
                return null;
            }

            var totalSeconds = years * SecondsPerKerbinYear + days * SecondsPerKerbinDay + timeSeconds;
            return IsValidGameTime(totalSeconds) ? totalSeconds : null;
        }

        private static bool TryConsumeWholeNumberUnit(ref string text, char unit, out long value)
        {
            value = 0;
            var unitIndex = text.IndexOf(unit);
            if (unitIndex < 0)
            {
                return false;
            }

            var numberText = text.Substring(0, unitIndex).Trim();
            if (!long.TryParse(numberText, NumberStyles.Integer, CultureInfo.InvariantCulture, out value) || value < 0)
            {
                value = 0;
                return false;
            }

            text = text.Substring(unitIndex + 1).Trim();
            return true;
        }

        private static double? TryParseStrictClockTime(string value)
        {
            var parts = value.Split(':');
            if (parts.Length != 3)
            {
                return null;
            }

            if (!long.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var hours) ||
                !long.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var minutes) ||
                !long.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out var seconds))
            {
                return null;
            }

            if (hours < 0 || hours >= 6 || minutes < 0 || minutes >= 60 || seconds < 0 || seconds >= 60)
            {
                return null;
            }

            return hours * 3600 + minutes * 60 + seconds;
        }

        private static double? TryParseDurationUnits(string value)
        {
            var text = value.Trim();
            if (text.Length == 0)
            {
                return null;
            }

            var totalSeconds = 0d;
            var index = 0;
            var lastUnitOrder = -1;
            var usedUnits = new HashSet<char>();
            while (index < text.Length)
            {
                while (index < text.Length && char.IsWhiteSpace(text[index]))
                {
                    index++;
                }

                var numberStart = index;
                while (index < text.Length && char.IsDigit(text[index]))
                {
                    index++;
                }

                if (numberStart == index || index >= text.Length)
                {
                    return null;
                }

                if (!long.TryParse(text.Substring(numberStart, index - numberStart), NumberStyles.Integer, CultureInfo.InvariantCulture, out var amount) || amount <= 0)
                {
                    return null;
                }

                var unit = text[index++];
                if (!TryGetDurationUnit(unit, out var secondsPerUnit, out var unitOrder))
                {
                    return null;
                }

                if (!usedUnits.Add(unit) || unitOrder <= lastUnitOrder)
                {
                    return null;
                }

                lastUnitOrder = unitOrder;
                totalSeconds += amount * secondsPerUnit;
            }

            return totalSeconds > 0 && IsValidGameTime(totalSeconds) ? totalSeconds : null;
        }

        private static bool TryGetDurationUnit(char unit, out double secondsPerUnit, out int unitOrder)
        {
            switch (unit)
            {
                case 'y':
                    secondsPerUnit = SecondsPerKerbinYear;
                    unitOrder = 0;
                    return true;
                case 'M':
                    secondsPerUnit = SecondsPerKerbinMonth;
                    unitOrder = 1;
                    return true;
                case 'd':
                    secondsPerUnit = SecondsPerKerbinDay;
                    unitOrder = 2;
                    return true;
                case 'h':
                    secondsPerUnit = 3600;
                    unitOrder = 3;
                    return true;
                case 'm':
                    secondsPerUnit = 60;
                    unitOrder = 4;
                    return true;
                case 's':
                    secondsPerUnit = 1;
                    unitOrder = 5;
                    return true;
                default:
                    secondsPerUnit = 0;
                    unitOrder = 0;
                    return false;
            }
        }
    }
}
