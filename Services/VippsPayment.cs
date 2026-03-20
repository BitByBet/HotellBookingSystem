using HotelBookingSystem.Interfaces;

namespace HotelBookingSystem.Services;

public class VippsPayment : IPayable
{
    public string PhoneNumber { get; set; }

    public VippsPayment(string phoneNumber)
    {
        PhoneNumber = phoneNumber;
    }

    public bool ProcessPayment(decimal amount)
    {
        return true;
    }

    public string GetPaymentInfo()
    {
        return $"Vipps ({PhoneNumber})";
    }
}