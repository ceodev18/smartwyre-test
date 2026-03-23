using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services.Incentives;

public sealed class FixedRateRebateIncentiveCalculator : IIncentiveCalculator
{
    public IncentiveType HandledIncentive => IncentiveType.FixedRateRebate;

    public IncentiveCalculationResult Calculate(Rebate rebate, Product? product, CalculateRebateRequest request)
    {
        if (product is null || !product.SupportedIncentives.HasFlag(SupportedIncentiveType.FixedRateRebate))
            return IncentiveCalculationResult.Failed();

        if (rebate.Percentage == 0 || product.Price == 0 || request.Volume == 0)
            return IncentiveCalculationResult.Failed();

        var amount = product.Price * rebate.Percentage * request.Volume;
        return IncentiveCalculationResult.Ok(amount);
    }
}
