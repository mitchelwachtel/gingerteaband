using System.Text.Json;
using GingerTea.Models;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

// Usage: dotnet run --project Prerender -- <folder containing the published index.html>
var root = Path.GetFullPath(args.Length > 0 ? args[0] : "publish/wwwroot");
var indexPath = Path.Combine(root, "index.html");
var html = File.ReadAllText(indexPath);

const string start = "<div id=\"app\">";
const string end = "<div id=\"blazor-error-ui\">";
var a = html.IndexOf(start, StringComparison.Ordinal);
var b = html.IndexOf(end, StringComparison.Ordinal);
if (a < 0 || b < a) throw new InvalidOperationException("index.html does not look as expected; nothing changed.");

// "Today" for the build is the band's home time zone (Eastern), not the build server's clock (UTC).
// Set PRERENDER_TODAY=2026-12-12 to test how the page would look on another day.
Clock.Today = () =>
{
    if (DateOnly.TryParse(Environment.GetEnvironmentVariable("PRERENDER_TODAY"), out var forced)) return forced;
    try { return DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("America/New_York"))); }
    catch (TimeZoneNotFoundException) { return DateOnly.FromDateTime(DateTime.UtcNow.AddHours(-5)); }
};

var services = new ServiceCollection().AddLogging();
services.AddSingleton(new HttpClient(new LocalFiles(root)) { BaseAddress = new Uri("http://localhost/") });

await using var renderer = new HtmlRenderer(services.BuildServiceProvider(), LoggerFactory.Create(_ => { }));
var body = await renderer.Dispatcher.InvokeAsync(async () =>
{
    RenderFragment page = builder => { builder.OpenComponent<GingerTea.Pages.Home>(0); builder.CloseComponent(); };
    var output = await renderer.RenderComponentAsync<GingerTea.Layout.MainLayout>(
        ParameterView.FromDictionary(new Dictionary<string, object?> { ["Body"] = page }));
    await output.QuiescenceTask;
    return output.ToHtmlString();
});

if (!body.Contains("Upcoming Shows") || !body.Contains("Book Us"))
    throw new InvalidOperationException("Rendered page is missing expected content; nothing changed.");

html = html[..a] + start + "\n" + body + "\n    </div>\n\n    " + html[b..];

// Upcoming shows as structured data, for Google
var jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
List<T> ReadList<T>(string file)
{
    try { return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(Path.Combine(root, "data", file)), jsonOptions) ?? []; }
    catch (Exception ex) { Console.Error.WriteLine($"Could not read {file}: {ex.Message}"); return []; }
}
var showEntries = ReadList<ShowEntry>("shows.json");
var venues = ReadList<Venue>("venues.json");
var shows = ShowCatalog.Resolve(showEntries, venues, Console.Error.WriteLine);
var today = Clock.Today();
var jsonLd = ShowSchema.ToJsonLd(shows.Where(s => s.Date >= today).OrderBy(s => s.Date));
if (jsonLd is not null) html = html.Replace("</head>", "    " + jsonLd + "\n</head>");

File.WriteAllText(indexPath, html);
Console.WriteLine($"Prerendered {indexPath}");

// Lets the page "download" its data files straight from the published folder
class LocalFiles(string root) : HttpMessageHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        var path = Path.Combine(root, request.RequestUri!.AbsolutePath.TrimStart('/'));
        if (!File.Exists(path)) return new HttpResponseMessage(System.Net.HttpStatusCode.NotFound);
        return new HttpResponseMessage { Content = new StringContent(await File.ReadAllTextAsync(path, ct), System.Text.Encoding.UTF8, "application/json") };
    }
}
