namespace HotelBookingSystem.Models;

public class Suite : Room
{
    public bool HasJacuzzi { get; set; }
    public bool HasLounge { get; set; }

    public Suite(string roomNumber) : base(roomNumber, 3500)
    {
        RoomType = "Suite";
        MaxGuests = 4;
        HasJacuzzi = true;
        HasLounge = true;
    }

    public override void DisplayRoomInfo()
    {
        Console.WriteLine($"[{RoomNumber}] {RoomType} - {PricePerNight} kr/night - Max {MaxGuests} guests - HasJacuzzi: {HasJacuzzi} | HasLounge: {HasLounge}");
    }
}