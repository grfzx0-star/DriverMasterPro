using System;
using System.Globalization;

namespace DriverMasterPro.Services;

/// <summary>
/// Formats the UTC scan timestamp for display (F-19).
/// The value stored in the database stays untouched ISO-8601 UTC; only what the
/// user sees is converted to local time and formatted for the active language.
/// </summary>
public static class ScanTimeFormatter
{
    /// <summary>
    /// Converts an ISO-8601 UTC timestamp to a local, culture-aware short
    /// date/time string. Unparseable input is returned unchanged so a value
    /// never silently disappears from the UI; null or empty becomes an empty string.
    /// </summary>
    public static string Format(string? scanTimeUtc, CultureInfo? culture = null)
    {
        if (string.IsNullOrWhiteSpace(scanTimeUtc))
        {
            return string.Empty;
        }

        if (!DateTimeOffset.TryParse(
                scanTimeUtc,
                CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind,
                out DateTimeOffset parsed))
        {
            return scanTimeUtc;
        }

        return parsed.ToLocalTime().ToString("g", culture ?? CultureInfo.CurrentCulture);
    }
}
