using Stripe.Payments.Platform.U20231E504.Merchants.Domain.Model.Aggregates;
using Stripe.Payments.Platform.U20231e504.Merchants.Domain.Model.Queries;

namespace Stripe.Payments.Platform.U20231e504.Merchants.Application.QueryServices;


public interface IAccountQueryService
{
    Task<IEnumerable<Account>> Handle(GetAllAccountsQuery query);
}