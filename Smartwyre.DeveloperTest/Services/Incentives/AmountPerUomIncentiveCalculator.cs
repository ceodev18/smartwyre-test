using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services.Incentives;

public sealed class AmountPerUomIncentiveCalculator : IIncentiveCalculator
{
    public IncentiveType HandledIncentive => IncentiveType.AmountPerUom;

    public IncentiveCalculationResult Calculate(Rebate rebate, Product? product, CalculateRebateRequest request)
    {
        if (product is null || !product.SupportedIncentives.HasFlag(SupportedIncentiveType.AmountPerUom))
            return IncentiveCalculationResult.Failed();

        if (rebate.Amount == 0 || request.Volume == 0)
            return IncentiveCalculationResult.Failed();

        var amount = rebate.Amount * request.Volume;
        return IncentiveCalculationResult.Ok(amount);
    }
}
