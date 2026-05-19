using System.ComponentModel.DataAnnotations;

namespace EventBookingSystem.Web.Models;

public class Attendee : Person
{
    [Required, StringLength(30)]
    public string MemberCode { get; set; } = string.Empty;

    [StringLength(100)]
    public string City { get; set; } = string.Empty;

    [StringLength(30)]
    public string Status { get; set; } = "Active";

    public List<Booking> Bookings { get; set; } = new();

    public override string GetDisplayName() => $"{FirstName} {LastName}";
}
