namespace HotelBookingSystem.Models;

public abstract class Room
{
    public string RoomNumber { get; set; }
    public string RoomType { get; protected set; }
    public decimal PricePerNight { get; set; }
    public bool IsAvailable { get; set; } = true;
    public int MaxGuests { get; protected set; }

    public Room(string roomNumber, decimal pricePerNight)
    {
        RoomNumber = roomNumber;
        PricePerNight = pricePerNight;
    }

    public abstract void DisplayRoomInfo();
}