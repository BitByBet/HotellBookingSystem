namespace HotelBookingSystem.Interfaces;

public interface IPayable
{
    bool ProcessPayment(decimal amount);
    string GetPaymentInfo();
}