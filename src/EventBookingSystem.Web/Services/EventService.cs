using EventBookingSystem.Web.Data;
using EventBookingSystem.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace EventBookingSystem.Web.Services;

public class EventService : IEventService
{
    private readonly IDbContextFactory<AppDbContext> dbFactory;

    public EventService(IDbContextFactory<AppDbContext> dbFactory)
    {
        this.dbFactory = dbFactory;
    }

    public async Task<Attendee?> GetAttendeeByEmailAsync(string email)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Attendees.AsNoTracking().FirstOrDefaultAsync(a => a.Email == email);
    }

    public async Task<DashboardSummary> GetSummaryAsync(string email)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var attendee = await db.Attendees.FirstOrDefaultAsync(a => a.Email == email);
        if (attendee is null)
        {
            return new DashboardSummary();
        }

        var bookings = await db.Bookings
            .Where(b => b.AttendeeId == attendee.Id && b.Status != "Cancelled")
            .ToListAsync();

        return new DashboardSummary
        {
            TotalEvents = await db.Events.CountAsync(),
            UpcomingEvents = await db.Events.CountAsync(e => e.EventDate >= DateTime.Today),
            MyBookings = bookings.Count,
            TotalSpent = bookings.Sum(b => b.TotalAmount),
            OpenTickets = await db.SupportTickets.CountAsync(t => t.AttendeeId == attendee.Id && t.Status != "Closed"),
            UnreadNotifications = await db.Notifications.CountAsync(n => !n.IsRead)
        };
    }

    public async Task<List<EventItem>> GetEventsAsync(string? search = null, string? category = null)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var query = db.Events.AsNoTracking()
            .Include(e => e.EventCategory)
            .Include(e => e.Venue)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(e => e.Title.ToLower().Contains(term) || e.Description.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(category) && category != "All")
        {
            query = query.Where(e => e.EventCategory != null && e.EventCategory.Name == category);
        }

        return await query.OrderBy(e => e.EventDate).ToListAsync();
    }

    public async Task<List<EventCategory>> GetCategoriesAsync()
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.EventCategories.AsNoTracking().OrderBy(c => c.Name).ToListAsync();
    }

    public async Task<List<Booking>> GetBookingsAsync(string email)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var attendee = await db.Attendees.FirstOrDefaultAsync(a => a.Email == email);
        if (attendee is null) return new();

        return await db.Bookings.AsNoTracking()
            .Include(b => b.EventItem).ThenInclude(e => e!.Venue)
            .Include(b => b.EventItem).ThenInclude(e => e!.EventCategory)
            .Where(b => b.AttendeeId == attendee.Id)
            .OrderByDescending(b => b.Id)
            .ToListAsync();
    }

    public async Task BookEventAsync(string email, int eventId, int ticketCount)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var attendee = await db.Attendees.FirstOrDefaultAsync(a => a.Email == email);
        var eventItem = await db.Events.FirstOrDefaultAsync(e => e.Id == eventId);
        if (attendee is null || eventItem is null || ticketCount <= 0 || eventItem.AvailableSeats < ticketCount)
        {
            return;
        }

        var total = eventItem.TicketPrice * ticketCount;
        eventItem.BookedSeats += ticketCount;
        var booking = new Booking
        {
            AttendeeId = attendee.Id,
            EventItemId = eventItem.Id,
            TicketCount = ticketCount,
            TotalAmount = total,
            Status = "Confirmed"
        };
        db.Bookings.Add(booking);
        await db.SaveChangesAsync();

        db.Payments.Add(new Payment { BookingId = booking.Id, Amount = total, Method = "Card", Status = "Paid" });
        await db.SaveChangesAsync();
    }

    public async Task CancelBookingAsync(int bookingId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var booking = await db.Bookings.Include(b => b.EventItem).FirstOrDefaultAsync(b => b.Id == bookingId);
        if (booking is null || booking.Status == "Cancelled")
        {
            return;
        }

        booking.Status = "Cancelled";
        if (booking.EventItem is not null)
        {
            booking.EventItem.BookedSeats = Math.Max(0, booking.EventItem.BookedSeats - booking.TicketCount);
        }
        await db.SaveChangesAsync();
    }

    public async Task<List<Payment>> GetPaymentsAsync(string email)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var attendee = await db.Attendees.FirstOrDefaultAsync(a => a.Email == email);
        if (attendee is null) return new();

        return await db.Payments.AsNoTracking()
            .Include(p => p.Booking).ThenInclude(b => b!.EventItem)
            .Where(p => p.Booking != null && p.Booking.AttendeeId == attendee.Id)
            .OrderByDescending(p => p.PaidAt)
            .ToListAsync();
    }

    public async Task<List<NotificationItem>> GetNotificationsAsync()
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Notifications.AsNoTracking().OrderByDescending(n => n.Id).ToListAsync();
    }

    public async Task MarkNotificationReadAsync(int id)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var notification = await db.Notifications.FindAsync(id);
        if (notification is null) return;
        notification.IsRead = true;
        await db.SaveChangesAsync();
    }

    public async Task<List<SupportTicket>> GetTicketsAsync(string email)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var attendee = await db.Attendees.FirstOrDefaultAsync(a => a.Email == email);
        if (attendee is null) return new();

        return await db.SupportTickets.AsNoTracking()
            .Where(t => t.AttendeeId == attendee.Id)
            .OrderByDescending(t => t.Id)
            .ToListAsync();
    }

    public async Task AddTicketAsync(string email, SupportTicket ticket)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var attendee = await db.Attendees.FirstOrDefaultAsync(a => a.Email == email);
        if (attendee is null) return;

        ticket.AttendeeId = attendee.Id;
        ticket.Status = "Open";
        db.SupportTickets.Add(ticket);
        await db.SaveChangesAsync();
    }
}
