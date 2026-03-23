using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services.Incentives;

public sealed class FixedCashAmountIncentiveCalculator : IIncentiveCalculator
{
    public IncentiveType HandledIncentive => IncentiveType.FixedCashAmount;

    public IncentiveCalculationResult Calculate(Rebate rebate, Product? product, CalculateRebateRequest request)
    {
        if (product is null || !product.SupportedIncentives.HasFlag(SupportedIncentiveType.FixedCashAmount))
            return IncentiveCalculationResult.Failed();

        if (rebate.Amount == 0)
            return IncentiveCalculationResult.Failed();

        return IncentiveCalculationResult.Ok(rebate.Amount);
    }
}
