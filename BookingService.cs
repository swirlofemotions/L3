using System;

public class BookingService
{
    public BookingService(ILogger logger, INotificationService notificationService)
    {
        Logger = logger;
        NotificationService = notificationService;
    }

    public ILogger Logger { get; set; }
    public INotificationService NotificationService { get; set; }

    public Booking CreateBooking(Room room, DateTime startDate, DateTime endDate, double price, string guestName)
    {
        // ИЗВЛЕЧЁННЫЙ МЕТОД ВАЛИДАЦИИ
        if (!IsValidBookingData(startDate, endDate, price, guestName))
            return null;

        var booking = BuildBooking(room, startDate, endDate, price, guestName);

        Logger.Log($"Booking created: {guestName} for {room.Name}");
        NotificationService.SendNotification($"Booking confirmed for {guestName}");

        return booking;
    }

    // НОВЫЙ ИЗВЛЕЧЁННЫЙ МЕТОД 1
    private bool IsValidBookingData(DateTime startDate, DateTime endDate, double price, string guestName)
    {
        if (startDate >= endDate)
        {
            Logger.Log("Invalid dates");
            return false;
        }

        if (price < 0)
        {
            Logger.Log("Invalid price");
            return false;
        }

        if (string.IsNullOrEmpty(guestName))
        {
            Logger.Log("Guest name is required");
            return false;
        }

        return true;
    }

    // НОВЫЙ ИЗВЛЕЧЁННЫЙ МЕТОД 2
    private Booking BuildBooking(Room room, DateTime startDate, DateTime endDate, double price, string guestName)
    {
        return new Booking
        {
            Room = room,
            StartDate = startDate,
            EndDate = endDate,
            Price = price,
            GuestName = guestName,
            CreatedAt = DateTime.Now
        };
    }
}
