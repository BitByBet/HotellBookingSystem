namespace HotelBookingSystem.Models;

public abstract class Guest
{
    private static int guestCounter = 1;

    public string GuestId { get; private set; }
    public string Name { get; set; }
    public string Email { get; set; }

    public List<Booking> ActiveBookings { get; set; } = new List<Booking>();

    public Guest(string name, string email)
    {
        GuestId = $"G{guestCounter:D3}";
        guestCounter++;

        Name = name;
        Email = email;
    }

    public abstract decimal GetDiscount(decimal basePrice);
}