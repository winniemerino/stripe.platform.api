using Microsoft.EntityFrameworkCore;
using Stripe.Payments.Platform.U20231E504.Merchants.Domain.Model.Aggregates;
using Stripe.Payments.Platform.U20231e504.Merchants.Domain.Model.ValueObjects;

namespace Stripe.Payments.Platform.U20231E504.Merchants.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

public static class AccountSeeder
{
    public static async Task SeedAsync(DbContext context, CancellationToken cancellationToken)
    {
        // 1. Si ya hay cuentas, no hace nada
        if (await context.Set<Account>().AnyAsync(cancellationToken)) return;

        // 2. Si no hay, las agrega
        context.Set<Account>().AddRange(
            new Account(1, "Retail Corp", new TaxIdentity("TX-991", "PE"),
                AccountStatus.Verified, new Money(0.0m, "USD")),
            new Account(2, "Tech Services", new TaxIdentity("TX-882", "US"),
                AccountStatus.Verified, new Money(0.0m, "USD")),
            new Account(3, "Global Goods", new TaxIdentity("TX-773", "ES"),
                AccountStatus.Suspended, new Money(0.0m, "USD")),
            new Account(4, "Innovative Solutions", new TaxIdentity("TX-664", "MX"),
                AccountStatus.Verified, new Money(0.0m, "USD")),
            new Account(5, "Creative Studio", new TaxIdentity("TX-555", "CL"),
                AccountStatus.Verified, new Money(0.0m, "USD"))
        );
        // 3. Guarda
        await context.SaveChangesAsync(cancellationToken);
    }
}