namespace GingerTea.Models;

public record Show(DateOnly Date, string Venue, string City, string Time, string? TicketUrl);
