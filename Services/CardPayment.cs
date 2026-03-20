using HotelBookingSystem.Interfaces;

namespace HotelBookingSystem.Services;

public class CardPayment : IPayable
{
    public string CardNumber { get; set; }
    public string CardType { get; set; }

    public CardPayment(string cardNumber, string cardType)
    {
        CardNumber = cardNumber;
        CardType = cardType;
    }

    public bool ProcessPayment(decimal amount)
    {
        return true;
    }

    public string GetPaymentInfo()
    {
        string last4 = CardNumber.Substring(CardNumber.Length - 4);
        return $"{CardType} **** {last4}";
    }
}