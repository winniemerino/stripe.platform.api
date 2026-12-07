namespace Stripe.Payments.Platform.U20231e504.Merchants.Domain.Model.ValueObjects;

public record Money
{
   public decimal Amount { get; }
   public string Currency { get; }
   

    public Money(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }
}