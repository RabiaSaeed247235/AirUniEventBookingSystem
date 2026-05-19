using System.ComponentModel.DataAnnotations;

namespace EventBookingSystem.Web.Models;

public class Venue : BaseEntity
{
    [Required, StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(180)]
    public string Address { get; set; } = string.Empty;

    [StringLength(80)]
    public string City { get; set; } = string.Empty;

    public int Capacity { get; set; }
}
