namespace GingerTea.Models;

// The finished show used by the page and by Google's data. It is built from shows.json + venues.json (see Venue.cs).
// You don't edit this file to add shows.

public record Show(DateOnly Date, string Venue, string City, string Time, string? Url = null, string? Address = null,
                   string? EndTime = null, decimal? Price = null)
{
    /// <summary>True only for real web addresses (http or https).</summary>
    public bool HasUrl => Uri.TryCreate(Url, UriKind.Absolute, out var uri)
                          && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp);
}
