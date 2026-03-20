using HotelBookingSystem.Interfaces;

namespace HotelBookingSystem.Models;

public class Booking
{
    private static int bookingCounter = 1;

    public string BookingId { get; private set; }
    public Room Room { get; set; }
    public Guest Guest { get; set; }
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public IPayable PaymentMethod { get; set; }
    public bool IsPaid { get; set; }

    public Booking(Room room, Guest guest, DateTime checkIn, DateTime checkOut, IPayable payment)
    {
        BookingId = $"BK{bookingCounter:D3}";
        bookingCounter++;

        Room = room;
        Guest = guest;
        CheckInDate = checkIn;
        CheckOutDate = checkOut;
        PaymentMethod = payment;
    }

    public decimal CalculateTotalPrice()
    {
        int nights = (CheckOutDate - CheckInDate).Days;
        decimal total = nights * Room.PricePerNight;

        return Guest.GetDiscount(total);
    }

    public void CheckIn()
    {
        Room.IsAvailable = false;
    }

    public void CheckOut()
    {
        Room.IsAvailable = true;
        Console.WriteLine($"Booking {BookingId} checked out.");
    }
}