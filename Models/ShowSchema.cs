using System.Globalization;
using System.Text.Json;

namespace GingerTea.Models;

/// <summary>Builds schema.org Event data (JSON-LD) from the shows list.</summary>
public static class ShowSchema
{
    private const string SiteUrl = "https://gingerteaband.com/";
    private const string Image = "https://gingerteaband.com/images/og-image.jpg";

    public static string? ToJsonLd(IEnumerable<Show> shows)
    {
        var events = shows.Select(ToEvent).ToList();
        if (events.Count == 0) return null;

        var json = JsonSerializer.Serialize(new Dictionary<string, object>
        {
            ["@context"] = "https://schema.org",
            ["@graph"] = events
        });
        // the default encoder already escapes < > & so the text can't break out of the script tag
        return $"<script type=\"application/ld+json\">{json}</script>";
    }

    private static Dictionary<string, object> ToEvent(Show s)
    {
        var start = s.Date.ToString("yyyy-MM-dd");
        if (DateTime.TryParse(s.Time, CultureInfo.InvariantCulture, DateTimeStyles.None, out var t))
            start += "T" + t.ToString("HH:mm");

        var address = new Dictionary<string, object>
        {
            ["@type"] = "PostalAddress",
            ["addressLocality"] = s.City,
            ["addressRegion"] = "GA",
            ["addressCountry"] = "US"
        };
        if (!string.IsNullOrWhiteSpace(s.Address)) address["streetAddress"] = s.Address;

        var ev = new Dictionary<string, object>
        {
            ["@type"] = "Event",
            ["name"] = $"Ginger Tea at {s.Venue}",
            ["description"] = $"Ginger Tea, a 90s cover band from Perry, GA, plays live at {s.Venue} in {s.City}, GA.",
            ["image"] = Image,
            ["startDate"] = start,
            ["eventStatus"] = "https://schema.org/EventScheduled",
            ["eventAttendanceMode"] = "https://schema.org/OfflineEventAttendanceMode",
            ["location"] = new Dictionary<string, object>
            {
                ["@type"] = "Place",
                ["name"] = s.Venue,
                ["address"] = address
            },
            ["performer"] = new Dictionary<string, object> { ["@type"] = "MusicGroup", ["name"] = "Ginger Tea", ["url"] = SiteUrl },
            ["organizer"] = new Dictionary<string, object> { ["@type"] = "Organization", ["name"] = "Ginger Tea", ["url"] = SiteUrl }
        };

        // Only added when you fill them in; they are never guessed.
        if (!string.IsNullOrWhiteSpace(s.EndTime)
            && DateTime.TryParse(s.EndTime, CultureInfo.InvariantCulture, DateTimeStyles.None, out var endTime)
            && DateTime.TryParse(s.Time, CultureInfo.InvariantCulture, DateTimeStyles.None, out var startTime))
        {
            var endDay = endTime.TimeOfDay <= startTime.TimeOfDay ? s.Date.AddDays(1) : s.Date; // past midnight
            ev["endDate"] = endDay.ToString("yyyy-MM-dd") + "T" + endTime.ToString("HH:mm");
        }

        if (s.Price is { } price)
        {
            ev["offers"] = new Dictionary<string, object>
            {
                ["@type"] = "Offer",
                ["price"] = price.ToString(CultureInfo.InvariantCulture),
                ["priceCurrency"] = "USD",
                ["availability"] = "https://schema.org/InStock",
                ["url"] = s.HasUrl ? s.Url! : SiteUrl
            };
        }
        if (s.HasUrl) ev["url"] = s.Url!;
        return ev;
    }
}
