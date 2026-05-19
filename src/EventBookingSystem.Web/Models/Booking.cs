using System.ComponentModel.DataAnnotations;

namespace EventBookingSystem.Web.Models;

public class Booking : BaseEntity
{
    [Required]
    public int AttendeeId { get; set; }
    public Attendee? Attendee { get; set; }

    [Required]
    public int EventItemId { get; set; }
    public EventItem? EventItem { get; set; }

    [Range(1, 10)]
    public int TicketCount { get; set; } = 1;

    public decimal TotalAmount { get; set; }

    [StringLength(30)]
    public string Status { get; set; } = "Confirmed";
}
