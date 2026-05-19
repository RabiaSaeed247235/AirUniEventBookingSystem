using System.ComponentModel.DataAnnotations;

namespace EventBookingSystem.Web.Models;

public class EventItem : BaseEntity
{
    [Required, StringLength(120)]
    public string Title { get; set; } = string.Empty;

    [StringLength(700)]
    public string Description { get; set; } = string.Empty;

    public DateTime EventDate { get; set; } = DateTime.Today.AddDays(7);

    public decimal TicketPrice { get; set; }

    public int TotalSeats { get; set; }

    public int BookedSeats { get; set; }

    public int EventCategoryId { get; set; }
    public EventCategory? EventCategory { get; set; }

    public int VenueId { get; set; }
    public Venue? Venue { get; set; }

    public int AvailableSeats => Math.Max(0, TotalSeats - BookedSeats);
}
