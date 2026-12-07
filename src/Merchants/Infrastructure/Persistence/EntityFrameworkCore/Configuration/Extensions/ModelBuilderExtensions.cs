using Microsoft.EntityFrameworkCore;
using Stripe.Payments.Platform.U20231E504.Merchants.Domain.Model.Aggregates;

namespace Stripe.Payments.Platform.U20231E504.Merchants.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

public static class ModelBuilderExtensions
{
    public static void ApplyMerchantsConfiguration(this ModelBuilder builder)
    {
        builder.Entity<Account>().HasKey(a => a.Id);
        builder.Entity<Account>().Property(a => a.BusinessName).IsRequired();
        builder.Entity<Account>().OwnsOne(account => account.TaxIdentity, taxIdentity =>
        {
            taxIdentity.Property(value => value.TaxId).HasColumnName("tax_id");
            taxIdentity.Property(value => value.CountryCode).HasColumnName("country_code");
        });

        builder.Entity<Account>().OwnsOne(account => account.TotalProcessedPayment, totalProcessedPayment =>
        {
            totalProcessedPayment.Property(value => value.Amount ).HasColumnName("total_processed_amount").HasPrecision(18,2);
            totalProcessedPayment.Property(value => value.Currency).HasColumnName("currency");
        });
        
        builder.Entity<Account>().Property(value => value.AccountStatus).HasConversion<string>();
        
    }
}