using System.ComponentModel.DataAnnotations;

namespace EventBookingSystem.Web.Models;

public class EventCategory : BaseEntity
{
    [Required, StringLength(80)]
    public string Name { get; set; } = string.Empty;

    [StringLength(400)]
    public string Description { get; set; } = string.Empty;

    public List<EventItem> Events { get; set; } = new();
}
