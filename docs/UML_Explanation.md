# UML Explanation

The system uses `Person` as a base class and `Attendee` as the derived class. `EventItem` is related to `EventCategory` and `Venue`. `Booking` connects an attendee with an event. `Payment` is connected to a booking. `SupportTicket` is owned by an attendee.

Collections are used through lists such as `Attendee.Bookings` and `EventCategory.Events`.
