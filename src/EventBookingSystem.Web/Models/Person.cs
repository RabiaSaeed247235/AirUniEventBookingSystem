using System.ComponentModel.DataAnnotations;

namespace EventBookingSystem.Web.Models;

public abstract class Person : BaseEntity
{
    [Required, StringLength(80)]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(80)]
    public string LastName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(160)]
    public string Email { get; set; } = string.Empty;

    public virtual string GetDisplayName() => $"{FirstName} {LastName}";
}
