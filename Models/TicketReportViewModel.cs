namespace HelpdeskApp.Models;

public class TicketReportViewModel
{
    public DateTime GeneratedAt { get; set; } = DateTime.Now;

    public int TotalTickets { get; set; }
    public int ActiveTickets { get; set; }
    public int ClosedTickets { get; set; }

    public double ClosedPercentage => TotalTickets > 0
        ? Math.Round(ClosedTickets * 100.0 / TotalTickets, 1)
        : 0;

    public List<CategoryStatistics> Categories { get; set; } = new();
}

public class CategoryStatistics
{
    public string CategoryName { get; set; } = "";
    public int TotalTickets { get; set; }
    public int ActiveTickets { get; set; }
    public int ClosedTickets { get; set; }
}