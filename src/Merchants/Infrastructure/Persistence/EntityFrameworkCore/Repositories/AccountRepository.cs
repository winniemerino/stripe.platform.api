using Stripe.Payments.Platform.U20231E504.Merchants.Domain.Model.Aggregates;
using Stripe.Payments.Platform.U20231e504.Merchants.Domain.Repositories;
using Stripe.Payments.Platform.U20231e504.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Stripe.Payments.Platform.U20231e504.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

namespace Stripe.Payments.Platform.U20231e504.Merchants.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

public class AccountRepository(AppDbContext context)
    : BaseRepository<Account>(context), IAccountRepository;
