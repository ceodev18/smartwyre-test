using Smartwyre.DeveloperTest.Services.Incentives;
using Smartwyre.DeveloperTest.Types;
using Xunit;

namespace Smartwyre.DeveloperTest.Tests;

public class IncentiveCalculatorTests
{
    private static readonly CalculateRebateRequest Request = new() { Volume = 5m };

    [Fact]
    public void FixedCashAmount_succeeds_when_product_supports_and_amount_positive()
    {
        var calc = new FixedCashAmountIncentiveCalculator();
        var rebate = new Rebate { Amount = 25m };
        var product = new Product { SupportedIncentives = SupportedIncentiveType.FixedCashAmount };

        var result = calc.Calculate(rebate, product, Request);

        Assert.True(result.Success);
        Assert.Equal(25m, result.Amount);
    }

    [Fact]
    public void FixedCashAmount_fails_when_amount_is_zero()
    {
        var calc = new FixedCashAmountIncentiveCalculator();
        var rebate = new Rebate { Amount = 0m };
        var product = new Product { SupportedIncentives = SupportedIncentiveType.FixedCashAmount };

        var result = calc.Calculate(rebate, product, Request);

        Assert.False(result.Success);
    }

    [Fact]
    public void FixedRateRebate_computes_price_times_percentage_times_volume()
    {
        var calc = new FixedRateRebateIncentiveCalculator();
        var rebate = new Rebate { Percentage = 0.1m };
        var product = new Product { Price = 100m, SupportedIncentives = SupportedIncentiveType.FixedRateRebate };
        var request = new CalculateRebateRequest { Volume = 4m };

        var result = calc.Calculate(rebate, product, request);

        Assert.True(result.Success);
        Assert.Equal(40m, result.Amount);
    }

    [Fact]
    public void AmountPerUom_multiplies_amount_by_volume()
    {
        var calc = new AmountPerUomIncentiveCalculator();
        var rebate = new Rebate { Amount = 3m };
        var product = new Product { SupportedIncentives = SupportedIncentiveType.AmountPerUom };
        var request = new CalculateRebateRequest { Volume = 10m };

        var result = calc.Calculate(rebate, product, request);

        Assert.True(result.Success);
        Assert.Equal(30m, result.Amount);
    }
}
