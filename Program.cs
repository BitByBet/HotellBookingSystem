using HotelBookingSystem.Models;

SingleRoom single = new SingleRoom("101");
DoubleRoom doubleRoom = new DoubleRoom("201");
Suite suite = new Suite("301");

single.DisplayRoomInfo();
doubleRoom.DisplayRoomInfo();
suite.DisplayRoomInfo();