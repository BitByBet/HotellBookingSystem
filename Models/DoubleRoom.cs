namespace HotelBookingSystem.Models;

public class DoubleRoom : Room
{
    public bool HasExtraBed { get; set; }

    public DoubleRoom(string roomNumber) : base(roomNumber, 1200)
    {
        RoomType = "Double Room";
        MaxGuests = 2;
        HasExtraBed = false;
    }

    public override void DisplayRoomInfo()
    {
        Console.WriteLine($"[{RoomNumber}] {RoomType} - {PricePerNight} kr/night - Max {MaxGuests} guests - HasExtraBed: {HasExtraBed}");
    }
}