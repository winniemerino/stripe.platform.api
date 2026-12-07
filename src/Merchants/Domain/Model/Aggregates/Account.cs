using Stripe.Payments.Platform.U20231e504.Merchants.Domain.Model.ValueObjects;
using Stripe.Payments.Platform.U20231e504.Shared.Domain.Model.Entities;
namespace Stripe.Payments.Platform.U20231E504.Merchants.Domain.Model.Aggregates;

public class Account : IAuditableEntity
{
    public long Id { get; private set; }
    public string BusinessName { get; private set; }
    public TaxIdentity TaxIdentity { get; private set; }
    public AccountStatus AccountStatus { get; private set; }
    public Money TotalProcessedPayment { get; private set; }
    public DateTime? LastTransactionDate { get; private set; }
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }

    private Account() { }

    public Account(long id, string businessName, TaxIdentity taxIdentity,
        AccountStatus accountStatus, Money totalProcessedPayment)
    {
        Id = id;
        BusinessName = businessName;
        TaxIdentity = taxIdentity;
        AccountStatus = accountStatus;
        TotalProcessedPayment = totalProcessedPayment;
    }

    public bool IsProcessingAllowed() => AccountStatus == AccountStatus.Verified;

    public void RegisterPayment(decimal amount, DateTime transactionDate)
    {
        LastTransactionDate = transactionDate;
        TotalProcessedPayment = new Money(TotalProcessedPayment.Amount + amount,
            TotalProcessedPayment.Currency);
    }
}