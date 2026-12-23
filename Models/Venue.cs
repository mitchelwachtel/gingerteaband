namespace GingerTea.Models;

// One entry in data/venues.json. Add a venue once, then any show can point to it by Id.
// Id is a short lowercase nickname you make up (for example "the-den"). Shows refer to it, so don't change it later.
// Url is optional: the venue's website or Facebook page.
public record Venue(string Id, string Name, string City, string? Address = null, string? Url = null);

// One entry in data/shows.json. Venue is the Id of an entry in venues.json.
// Url is optional: a link to this specific event. If set, it wins over the venue's own Url.
// EndTime and Price are optional and only used for Google's show listings (not displayed).
public record ShowEntry(DateOnly Date, string Venue, string Time, string? EndTime = null, decimal? Price = null, string? Url = null);

public static class ShowCatalog
{
    /// <summary>Joins each show to its venue. A show whose venue id isn't in venues.json is skipped and reported through onProblem.</summary>
    public static List<Show> Resolve(IEnumerable<ShowEntry> entries, IEnumerable<Venue> venues, Action<string>? onProblem = null)
    {
        var byId = new Dictionary<string, Venue>(StringComparer.OrdinalIgnoreCase);
        foreach (var v in venues) byId[v.Id.Trim()] = v;

        var shows = new List<Show>();
        foreach (var e in entries)
        {
            if (!byId.TryGetValue((e.Venue ?? "").Trim(), out var v))
            {
                onProblem?.Invoke($"Show on {e.Date:yyyy-MM-dd} uses venue \"{e.Venue}\", which is not in venues.json. It was skipped.");
                continue;
            }
            shows.Add(new Show(e.Date, v.Name, v.City, e.Time,
                               Url: string.IsNullOrWhiteSpace(e.Url) ? v.Url : e.Url,
                               Address: v.Address, EndTime: e.EndTime, Price: e.Price));
        }
        return shows;
    }
}
