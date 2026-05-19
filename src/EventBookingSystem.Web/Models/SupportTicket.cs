using System.ComponentModel.DataAnnotations;

namespace EventBookingSystem.Web.Models;

public class SupportTicket : BaseEntity
{
    public int AttendeeId { get; set; }
    public Attendee? Attendee { get; set; }

    [Required, StringLength(120)]
    public string Subject { get; set; } = string.Empty;

    [Required, StringLength(800)]
    public string Description { get; set; } = string.Empty;

    [StringLength(30)]
    public string Status { get; set; } = "Open";
}
