namespace EventBookingSystem.Web.Services;

public class EventSessionState
{
    public string CurrentEmail { get; private set; } = "ayaan@events.local";

    public void SetEmail(string email)
    {
        CurrentEmail = email;
    }
}
