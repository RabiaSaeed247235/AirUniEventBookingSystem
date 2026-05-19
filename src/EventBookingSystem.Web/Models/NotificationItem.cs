using System.ComponentModel.DataAnnotations;

namespace EventBookingSystem.Web.Models;

public class NotificationItem : BaseEntity
{
    [Required, StringLength(120)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(700)]
    public string Message { get; set; } = string.Empty;

    public bool IsRead { get; set; }
}
