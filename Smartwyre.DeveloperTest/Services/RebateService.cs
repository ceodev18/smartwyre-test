using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Services.Incentives;
using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services;

public class RebateService : IRebateService
{
    private readonly IRebateDataStore _rebateDataStore;
    private readonly IProductDataStore _productDataStore;
    private readonly IncentiveCalculatorRegistry _incentiveCalculators;

    public RebateService(
        IRebateDataStore rebateDataStore,
        IProductDataStore productDataStore,
        IncentiveCalculatorRegistry incentiveCalculators)
    {
        _rebateDataStore = rebateDataStore;
        _productDataStore = productDataStore;
        _incentiveCalculators = incentiveCalculators;
    }

    public CalculateRebateResult Calculate(CalculateRebateRequest request)
    {
        var result = new CalculateRebateResult();

        var rebate = _rebateDataStore.GetRebate(request.RebateIdentifier);
        if (rebate is null)
            return result;

        var product = _productDataStore.GetProduct(request.ProductIdentifier);

        if (!_incentiveCalculators.TryGetCalculator(rebate.Incentive, out var calculator))
            return result;

        var calculation = calculator.Calculate(rebate, product, request);
        if (!calculation.Success)
            return result;

        result.Success = true;
        result.RebateAmount = calculation.Amount;
        _rebateDataStore.StoreCalculationResult(rebate, calculation.Amount);

        return result;
    }
}
