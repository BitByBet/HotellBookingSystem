using HotelBookingSystem.Models;
using HotelBookingSystem.Services;

namespace HotelBookingSystem.Tests;

public static class TestRunner
{
    public static void RunTests()
    {
        Console.WriteLine("\n=== RUNNING TESTS ===");

        TestVipDiscount();
        TestTotalPrice();
        TestRoomUnavailable();
        TestCheckOut();
    }

    static void PrintResult(string testName, bool result)
    {
        if (result)
            Console.WriteLine($"{testName}: PASSED");
        else
            Console.WriteLine($"{testName}: FAILED");
    }

    // TEST 1
    static void TestVipDiscount()
    {
        VipGuest vip = new VipGuest("Test", "test@test.com");
        decimal result = vip.GetDiscount(1000);

        PrintResult("VIP Discount", result == 850);
    }

    // TEST 2
    static void TestTotalPrice()
    {
        SingleRoom room = new SingleRoom("101");
        RegularGuest guest = new RegularGuest("Test", "test@test.com");
        CardPayment payment = new CardPayment("1234", "Visa");

        Booking booking = new Booking(
            room,
            guest,
            new DateTime(2026, 1, 1),
            new DateTime(2026, 1, 4),
            payment
        );

        decimal result = booking.CalculateTotalPrice();

        PrintResult("Total Price", result == 2400);
    }

    // TEST 3
    static void TestRoomUnavailable()
    {
        Hotel hotel = new Hotel("Test");

        var room = new SingleRoom("101");
        var guest = new RegularGuest("Test", "test@test.com");

        hotel.Rooms.Add(room);
        hotel.Guests.Add(guest);

        var payment = new CardPayment("1234", "Visa");

        hotel.CreateBooking(guest.GuestId, room.RoomNumber, DateTime.Now, DateTime.Now.AddDays(1), payment);

        // prøv å booke samme rom igjen
        var result = hotel.CreateBooking(guest.GuestId, room.RoomNumber, DateTime.Now, DateTime.Now.AddDays(1), payment);

        PrintResult("Room unavailable", result == null);
    }

    // TEST 4
    static void TestCheckOut()
    {
        var room = new SingleRoom("101");
        var guest = new RegularGuest("Test", "test@test.com");
        var payment = new CardPayment("1234", "Visa");

        var booking = new Booking(room, guest, DateTime.Now, DateTime.Now.AddDays(1), payment);

        booking.CheckIn();
        booking.CheckOut();

        PrintResult("CheckOut frees room", room.IsAvailable == true);
    }
}