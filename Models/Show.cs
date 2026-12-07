namespace GingerTea.Models;

// Address is optional: a full street address helps Google show your shows in search results.
public record Show(DateOnly Date, string Venue, string City, string Time, string? TicketUrl, string? Address = null);
