using EventBookingSystem.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace EventBookingSystem.Web.Data;

public static class SeedData
{
    public static async Task InitializeAsync(AppDbContext db)
    {
        if (await db.Attendees.AnyAsync())
        {
            return;
        }

        var attendees = new[]
        {
            new Attendee { FirstName = "Ayaan", LastName = "Raza", Email = "ayaan@events.local", MemberCode = "ATT-1001", City = "Lahore" },
            new Attendee { FirstName = "Maham", LastName = "Noor", Email = "maham@events.local", MemberCode = "ATT-1002", City = "Islamabad" },
            new Attendee { FirstName = "Danish", LastName = "Ali", Email = "danish@events.local", MemberCode = "ATT-1003", City = "Karachi" }
        };

        var categories = new[]
        {
            new EventCategory { Name = "Technology", Description = "Conferences, workshops and product demos." },
            new EventCategory { Name = "Music", Description = "Concerts and entertainment shows." },
            new EventCategory { Name = "Education", Description = "Seminars, trainings and learning sessions." }
        };

        var venues = new[]
        {
            new Venue { Name = "Expo Center Hall A", Address = "Johar Town", City = "Lahore", Capacity = 600 },
            new Venue { Name = "City Auditorium", Address = "Blue Area", City = "Islamabad", Capacity = 350 },
            new Venue { Name = "Seaview Convention Hall", Address = "Clifton", City = "Karachi", Capacity = 500 }
        };

        db.Attendees.AddRange(attendees);
        db.EventCategories.AddRange(categories);
        db.Venues.AddRange(venues);
        await db.SaveChangesAsync();

        var tech = categories.First(c => c.Name == "Technology");
        var music = categories.First(c => c.Name == "Music");
        var edu = categories.First(c => c.Name == "Education");

        var events = new[]
        {
            new EventItem { Title = "Future Tech Summit", Description = "A full-day event on software, AI and cloud innovation.", EventDate = DateTime.Today.AddDays(8).AddHours(10), TicketPrice = 2500, TotalSeats = 200, BookedSeats = 35, EventCategoryId = tech.Id, VenueId = venues[0].Id },
            new EventItem { Title = "Creative Music Night", Description = "Live music event with local artists and food stalls.", EventDate = DateTime.Today.AddDays(12).AddHours(19), TicketPrice = 1800, TotalSeats = 300, BookedSeats = 120, EventCategoryId = music.Id, VenueId = venues[2].Id },
            new EventItem { Title = "Career Growth Workshop", Description = "Practical session on resume, interviews and professional growth.", EventDate = DateTime.Today.AddDays(15).AddHours(14), TicketPrice = 1200, TotalSeats = 100, BookedSeats = 28, EventCategoryId = edu.Id, VenueId = venues[1].Id },
            new EventItem { Title = "Startup Networking Meetup", Description = "Meet founders, investors and early-stage startup teams.", EventDate = DateTime.Today.AddDays(20).AddHours(17), TicketPrice = 1500, TotalSeats = 150, BookedSeats = 60, EventCategoryId = tech.Id, VenueId = venues[0].Id }
        };

        db.Events.AddRange(events);
        await db.SaveChangesAsync();

        var booking = new Booking { AttendeeId = attendees[0].Id, EventItemId = events[0].Id, TicketCount = 2, TotalAmount = 5000, Status = "Confirmed" };
        db.Bookings.Add(booking);
        db.Notifications.AddRange(
            new NotificationItem { Title = "Booking opened", Message = "Future Tech Summit tickets are now available." },
            new NotificationItem { Title = "Payment reminder", Message = "Please complete pending payments before the event date." });
        db.SupportTickets.Add(new SupportTicket { AttendeeId = attendees[0].Id, Subject = "Need invoice copy", Description = "Please provide my booking invoice.", Status = "Open" });
        await db.SaveChangesAsync();

        db.Payments.Add(new Payment { BookingId = booking.Id, Amount = booking.TotalAmount, Method = "Card", Status = "Paid" });
        await db.SaveChangesAsync();
    }
}
