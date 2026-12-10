namespace GingerTea.Models;

// Url is optional: a link to the event page or the venue's page. When it is set, the whole show card becomes a link.
// Address is optional: a full street address helps Google show your shows in search results.
// EndTime is optional (for example "10 PM"). Price is optional (0 = free, or the cover charge in dollars).
// EndTime and Price are only used for Google's show listings and are not displayed on the page.
public record Show(DateOnly Date, string Venue, string City, string Time, string? Url = null, string? Address = null,
                   string? EndTime = null, decimal? Price = null)
{
    /// <summary>True only for real web addresses (http or https).</summary>
    public bool HasUrl => Uri.TryCreate(Url, UriKind.Absolute, out var uri)
                          && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp);
}
