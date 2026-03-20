using HotelBookingSystem.Interfaces;

namespace HotelBookingSystem.Models;

public class Hotel
{
    public string Name { get; set; }

    public List<Room> Rooms { get; set; } = new List<Room>();
    public List<Guest> Guests { get; set; } = new List<Guest>();
    public List<Booking> BookingHistory { get; set; } = new List<Booking>();

    public Hotel(string name)
    {
        Name = name;
    }

    // Registrer gjest
    public void RegisterGuest(Guest guest)
    {
        if (Guests.Any(g => g.Email == guest.Email))
        {
            Console.WriteLine("Email already registered.");
            return;
        }

        Guests.Add(guest);
        Console.WriteLine($"Guest {guest.Name} registered with ID {guest.GuestId}");
    }

    // Finn ledige rom
    public List<Room> GetAvailableRooms(DateTime checkIn, DateTime checkOut)
    {
        return Rooms.Where(r => r.IsAvailable).ToList();
    }

    // Lag booking
    public Booking? CreateBooking(string guestId, string roomNumber, DateTime checkIn, DateTime checkOut, IPayable payment)
    {
        Guest? guest = Guests.FirstOrDefault(g => g.GuestId == guestId);
        Room? room = Rooms.FirstOrDefault(r => r.RoomNumber == roomNumber);

        if (guest == null)
        {
            Console.WriteLine("Guest not found.");
            return null;
        }

        if (room == null)
        {
            Console.WriteLine("Room not found.");
            return null;
        }

        if (!room.IsAvailable)
        {
            Console.WriteLine("Room is not available.");
            return null;
        }

        // Sjekk maks bookinger
        if (guest is RegularGuest regular && regular.ActiveBookings.Count >= 3)
        {
            Console.WriteLine("RegularGuest cannot have more than 3 active bookings.");
            return null;
        }

        if (guest is VipGuest vip && vip.ActiveBookings.Count >= 10)
        {
            Console.WriteLine("VipGuest cannot have more than 10 active bookings.");
            return null;
        }

        Booking booking = new Booking(room, guest, checkIn, checkOut, payment);

        decimal price = booking.CalculateTotalPrice();

        if (!payment.ProcessPayment(price))
        {
            Console.WriteLine("Payment failed.");
            return null;
        }

        booking.IsPaid = true;

        booking.CheckIn();

        guest.ActiveBookings.Add(booking);
        BookingHistory.Add(booking);

        if (guest is VipGuest vipGuest)
        {
            vipGuest.LoyaltyPoints += 10;
        }

        Console.WriteLine($"Booking {booking.BookingId} created. Total price: {price} kr");

        return booking;
    }

    // Kanseller booking
    public void CancelBooking(string bookingId)
    {
        Booking? booking = BookingHistory.FirstOrDefault(b => b.BookingId == bookingId);

        if (booking == null)
        {
            Console.WriteLine("Booking not found.");
            return;
        }

        booking.Room.IsAvailable = true;
        booking.Guest.ActiveBookings.Remove(booking);

        Console.WriteLine($"Booking {bookingId} cancelled.");
    }

    // Vis gjestens bookinger
    public void GetGuestBookings(string guestId)
    {
        Guest? guest = Guests.FirstOrDefault(g => g.GuestId == guestId);

        if (guest == null)
        {
            Console.WriteLine("Guest not found.");
            return;
        }

        foreach (var booking in guest.ActiveBookings)
        {
            Console.WriteLine($"Booking {booking.BookingId} - Room {booking.Room.RoomNumber} - {booking.CalculateTotalPrice()} kr");
        }
    }
}