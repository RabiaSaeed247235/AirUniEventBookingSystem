using System.ComponentModel.DataAnnotations;

namespace EventBookingSystem.Web.Models;

public class Payment : BaseEntity
{
    public int BookingId { get; set; }
    public Booking? Booking { get; set; }

    public decimal Amount { get; set; }

    [StringLength(30)]
    public string Method { get; set; } = "Card";

    [StringLength(30)]
    public string Status { get; set; } = "Paid";

    public DateTime PaidAt { get; set; } = DateTime.UtcNow;
}
