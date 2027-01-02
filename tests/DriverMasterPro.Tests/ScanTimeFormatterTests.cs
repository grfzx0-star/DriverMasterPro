using System;
using System.Globalization;
using DriverMasterPro.Services;
using Xunit;

namespace DriverMasterPro.Tests;

public sealed class ScanTimeFormatterTests
{
    private const string RawUtc = "2027-01-02T09:11:37.2571944Z";

    [Theory]
    [InlineData("de-DE")]
    [InlineData("en-US")]
    [InlineData("fr-FR")]
    [InlineData("es-ES")]
    [InlineData("ar-EG")]
    public void Format_RendersLocalTimeInsteadOfTheRawUtcString(string cultureName)
    {
        CultureInfo culture = CultureInfo.GetCultureInfo(cultureName);

        string text = ScanTimeFormatter.Format(RawUtc, culture);

        Assert.NotEqual(RawUtc, text);
        Assert.DoesNotContain("T", text);
        Assert.DoesNotContain("Z", text);
        Assert.Equal(
            DateTimeOffset.Parse(RawUtc, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind)
                .ToLocalTime()
                .ToString("g", culture),
            text);
    }

    [Fact]
    public void Format_RendersTheSameInstantWhateverTheCultureIs()
    {
        DateTimeOffset expected = DateTimeOffset.Parse(
            RawUtc, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind).ToLocalTime();

        foreach (string cultureName in new[] { "de-DE", "en-US", "fr-FR", "es-ES", "ar-EG" })
        {
            string text = ScanTimeFormatter.Format(RawUtc, CultureInfo.GetCultureInfo(cultureName));

            DateTime parsed = DateTime.Parse(
                text, CultureInfo.GetCultureInfo(cultureName), DateTimeStyles.None);

            Assert.Equal(expected.Year, parsed.Year);
            Assert.Equal(expected.Month, parsed.Month);
            Assert.Equal(expected.Day, parsed.Day);
            Assert.Equal(expected.Hour, parsed.Hour);
            Assert.Equal(expected.Minute, parsed.Minute);
        }
    }

    [Fact]
    public void Format_ReturnsEmptyStringForNullAndWhitespace()
    {
        Assert.Equal(string.Empty, ScanTimeFormatter.Format(null));
        Assert.Equal(string.Empty, ScanTimeFormatter.Format("   "));
    }

    [Fact]
    public void Format_KeepsUnparseableInputVisible()
    {
        Assert.Equal("not-a-date", ScanTimeFormatter.Format("not-a-date"));
    }
}
