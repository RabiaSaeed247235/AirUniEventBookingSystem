using EventBookingSystem.Web.Models;

namespace EventBookingSystem.Web.Services;

public interface IEventService
{
    Task<Attendee?> GetAttendeeByEmailAsync(string email);
    Task<DashboardSummary> GetSummaryAsync(string email);
    Task<List<EventItem>> GetEventsAsync(string? search = null, string? category = null);
    Task<List<EventCategory>> GetCategoriesAsync();
    Task<List<Booking>> GetBookingsAsync(string email);
    Task BookEventAsync(string email, int eventId, int ticketCount);
    Task CancelBookingAsync(int bookingId);
    Task<List<Payment>> GetPaymentsAsync(string email);
    Task<List<NotificationItem>> GetNotificationsAsync();
    Task MarkNotificationReadAsync(int id);
    Task<List<SupportTicket>> GetTicketsAsync(string email);
    Task AddTicketAsync(string email, SupportTicket ticket);
}
