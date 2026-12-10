namespace GingerTea.Models;

// Url is optional: a link to the event page or the venue's page. When it is set, the whole show card becomes a link.
// Address is optional: a full street address helps Google show your shows in search results.
public record Show(DateOnly Date, string Venue, string City, string Time, string? Url = null, string? Address = null)
{
    /// <summary>True only for real web addresses (http or https).</summary>
    public bool HasUrl => Uri.TryCreate(Url, UriKind.Absolute, out var uri)
                          && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp);
}
