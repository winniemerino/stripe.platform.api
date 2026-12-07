namespace Stripe.Payments.Platform.U20231e504.Merchants.Domain.Model.ValueObjects;

public record TaxIdentity
{
    public string TaxId { get; }
    public string CountryCode { get; }

    public TaxIdentity(string taxId, string countryCode)
    {
        TaxId = taxId;
        CountryCode = countryCode;
    }
    
}

