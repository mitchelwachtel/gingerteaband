namespace GingerTea.Models;

/// <summary>What "today" means when deciding which shows are still upcoming.</summary>
public static class Clock
{
    // In the browser this is the visitor's own date. The build step swaps in Eastern Time (see Prerender/Program.cs).
    public static Func<DateOnly> Today { get; set; } = () => DateOnly.FromDateTime(DateTime.Today);
}
