namespace HotelBookingSystem.Models;

public class SingleRoom : Room
{
    public bool HasDesk { get; set; }

    public SingleRoom(string roomNumber) : base(roomNumber, 800)
    {
        RoomType = "Single Room";
        MaxGuests = 1;
        HasDesk = true;
    }

    public override void DisplayRoomInfo()
    {
        Console.WriteLine($"[{RoomNumber}] {RoomType} - {PricePerNight} kr/night - Max {MaxGuests} guest - HasDesk: {HasDesk}");
    }
}