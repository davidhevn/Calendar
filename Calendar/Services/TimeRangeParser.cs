using System;
using System.Text.RegularExpressions;

namespace Calendar.Services
{
    public static class TimeRangeParser
    {
        private static readonly Regex RangePattern = new Regex(
            @"^\s*(\d{1,2})\s*:\s*(\d{2})\s*(?:-|–|to)\s*(\d{1,2})\s*:\s*(\d{2})\s*$",
            RegexOptions.IgnoreCase);

        private static readonly Regex SinglePattern = new Regex(
            @"^\s*(\d{1,2})\s*:\s*(\d{2})\s*$",
            RegexOptions.IgnoreCase);

        public static bool TryParse(string input, out string start, out string end, out string error)
        {
            start = null;
            end = null;
            error = null;

            if (string.IsNullOrWhiteSpace(input))
                return true;

            var text = input.Trim();
            var range = RangePattern.Match(text);
            if (range.Success)
            {
                if (!TryFormat(range.Groups[1].Value, range.Groups[2].Value, out start, out error))
                    return false;
                if (!TryFormat(range.Groups[3].Value, range.Groups[4].Value, out end, out error))
                    return false;
                return true;
            }

            var single = SinglePattern.Match(text);
            if (single.Success)
            {
                if (!TryFormat(single.Groups[1].Value, single.Groups[2].Value, out start, out error))
                    return false;
                end = null;
                return true;
            }

            error = "Use time like 09:45 - 10:30";
            return false;
        }

        private static bool TryFormat(string hourText, string minuteText, out string result, out string error)
        {
            result = null;
            error = null;

            if (!int.TryParse(hourText, out var hour) || !int.TryParse(minuteText, out var minute))
            {
                error = "Invalid time format";
                return false;
            }

            if (hour < 0 || hour > 23 || minute < 0 || minute > 59)
            {
                error = "Time must be between 00:00 and 23:59";
                return false;
            }

            result = $"{hour:00}:{minute:00}";
            return true;
        }
    }
}
