using HotelBookingSystem.Tests;
using HotelBookingSystem.Models;
using HotelBookingSystem.Services;
using HotelBookingSystem.Interfaces;

TestRunner.RunTests();


Hotel hotel = new Hotel("Test Hotel");

// Legg til rom
hotel.Rooms.Add(new SingleRoom("101"));
hotel.Rooms.Add(new DoubleRoom("201"));
hotel.Rooms.Add(new Suite("301"));

while (true)
{
    Console.WriteLine("\n=== HOTEL MENU ===");
    Console.WriteLine("1. Show rooms");
    Console.WriteLine("2. Register guest");
    Console.WriteLine("3. Create booking");
    Console.WriteLine("0. Exit");

    Console.Write("Choice: ");
    string? choice = Console.ReadLine();

    if (choice == "1")
    {
        Console.WriteLine("\nRooms:");
        foreach (var room in hotel.Rooms)
        {
            room.DisplayRoomInfo();
        }
    }
    else if (choice == "2")
    {
        Console.Write("Name: ");
        string? name = Console.ReadLine();

        Console.Write("Email: ");
        string? email = Console.ReadLine();

        if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email))
        {
            Console.WriteLine("Invalid input");
            continue;
        }

        Console.Write("Type (1 = Regular, 2 = VIP): ");
        string? type = Console.ReadLine();

        Guest guest;

        if (type == "2")
            guest = new VipGuest(name, email);
        else
            guest = new RegularGuest(name, email);

        hotel.RegisterGuest(guest);
    }
    else if (choice == "3")
    {
        Console.Write("Guest ID: ");
        string? guestId = Console.ReadLine();

        Console.Write("Room number: ");
        string? roomNumber = Console.ReadLine();

        if (string.IsNullOrEmpty(guestId) || string.IsNullOrEmpty(roomNumber))
        {
            Console.WriteLine("Invalid input");
            continue;
        }

        DateTime checkIn = DateTime.Now;
        DateTime checkOut = DateTime.Now.AddDays(2);

        Console.Write("Payment (1 = Card, 2 = Vipps): ");
        string? paymentChoice = Console.ReadLine();

        IPayable payment;

        if (paymentChoice == "2")
        {
            Console.Write("Phone number: ");
            string? phone = Console.ReadLine();

            if (string.IsNullOrEmpty(phone))
            {
                Console.WriteLine("Invalid phone");
                continue;
            }

            payment = new VippsPayment(phone);
        }
        else
        {
            Console.Write("Card number: ");
            string? card = Console.ReadLine();

            if (string.IsNullOrEmpty(card))
            {
                Console.WriteLine("Invalid card");
                continue;
            }

            payment = new CardPayment(card, "Visa");
        }

        hotel.CreateBooking(guestId, roomNumber, checkIn, checkOut, payment);
    }
    else if (choice == "0")
    {
        break;
    }
    else
    {
        Console.WriteLine("Invalid choice");
    }
} 