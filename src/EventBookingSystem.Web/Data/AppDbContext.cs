using EventBookingSystem.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace EventBookingSystem.Web.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Attendee> Attendees => Set<Attendee>();
    public DbSet<EventCategory> EventCategories => Set<EventCategory>();
    public DbSet<Venue> Venues => Set<Venue>();
    public DbSet<EventItem> Events => Set<EventItem>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<NotificationItem> Notifications => Set<NotificationItem>();
    public DbSet<SupportTicket> SupportTickets => Set<SupportTicket>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Attendee>().HasIndex(a => a.Email).IsUnique();
        modelBuilder.Entity<Booking>()
            .HasOne(b => b.Attendee)
            .WithMany(a => a.Bookings)
            .HasForeignKey(b => b.AttendeeId);
        modelBuilder.Entity<EventItem>()
            .HasOne(e => e.EventCategory)
            .WithMany(c => c.Events)
            .HasForeignKey(e => e.EventCategoryId);
    }
}
