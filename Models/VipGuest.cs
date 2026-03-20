namespace HotelBookingSystem.Models;

public class VipGuest : Guest
{
    public int LoyaltyPoints { get; set; }
    public int MaxBookings { get; } = 10;

    public VipGuest(string name, string email) : base(name, email)
    {
        LoyaltyPoints = 0;
    }

    public override decimal GetDiscount(decimal basePrice)
    {
        return basePrice * 0.85m;
    }
}