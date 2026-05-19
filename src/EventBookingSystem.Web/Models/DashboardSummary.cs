namespace EventBookingSystem.Web.Models;

public class DashboardSummary
{
    public int TotalEvents { get; set; }
    public int MyBookings { get; set; }
    public int UpcomingEvents { get; set; }
    public decimal TotalSpent { get; set; }
    public int OpenTickets { get; set; }
    public int UnreadNotifications { get; set; }
}
