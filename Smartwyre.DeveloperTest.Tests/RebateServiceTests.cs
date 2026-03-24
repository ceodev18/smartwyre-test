using Moq;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Services;
using Smartwyre.DeveloperTest.Services.Incentives;
using Smartwyre.DeveloperTest.Types;
using Xunit;

namespace Smartwyre.DeveloperTest.Tests;

public class RebateServiceTests
{
    private static RebateService CreateSut(
        Mock<IRebateDataStore>? rebateStore = null,
        Mock<IProductDataStore>? productStore = null)
    {
        rebateStore ??= new Mock<IRebateDataStore>();
        productStore ??= new Mock<IProductDataStore>();
        IIncentiveCalculator[] calculators =
        {
            new FixedCashAmountIncentiveCalculator(),
            new FixedRateRebateIncentiveCalculator(),
            new AmountPerUomIncentiveCalculator(),
        };
        var registry = new IncentiveCalculatorRegistry(calculators);
        return new RebateService(rebateStore.Object, productStore.Object, registry);
    }

    [Fact]
    public void Calculate_returns_failed_when_rebate_not_found()
    {
        var rebates = new Mock<IRebateDataStore>();
        rebates.Setup(x => x.GetRebate("missing")).Returns((Rebate?)null);
        var products = new Mock<IProductDataStore>();
        var sut = CreateSut(rebates, products);

        var result = sut.Calculate(new CalculateRebateRequest
        {
            RebateIdentifier = "missing",
            ProductIdentifier = "p",
            Volume = 1m,
        });

        Assert.False(result.Success);
        rebates.Verify(x => x.StoreCalculationResult(It.IsAny<Rebate>(), It.IsAny<decimal>()), Times.Never);
    }

    [Fact]
    public void Calculate_persists_and_returns_amount_for_fixed_rate_when_valid()
    {
        var rebate = new Rebate { Incentive = IncentiveType.FixedRateRebate, Percentage = 0.2m };
        var product = new Product { Price = 50m, SupportedIncentives = SupportedIncentiveType.FixedRateRebate };
        var rebates = new Mock<IRebateDataStore>();
        rebates.Setup(x => x.GetRebate("r1")).Returns(rebate);
        var products = new Mock<IProductDataStore>();
        products.Setup(x => x.GetProduct("p1")).Returns(product);
        decimal? stored = null;
        rebates
            .Setup(x => x.StoreCalculationResult(rebate, It.IsAny<decimal>()))
            .Callback<Rebate, decimal>((_, amount) => stored = amount);

        var sut = CreateSut(rebates, products);
        var result = sut.Calculate(new CalculateRebateRequest
        {
            RebateIdentifier = "r1",
            ProductIdentifier = "p1",
            Volume = 3m,
        });

        Assert.True(result.Success);
        Assert.Equal(30m, result.RebateAmount);
        Assert.Equal(30m, stored);
    }

    [Fact]
    public void Calculate_does_not_store_when_validation_fails()
    {
        var rebate = new Rebate { Incentive = IncentiveType.FixedCashAmount, Amount = 10m };
        var product = new Product { SupportedIncentives = SupportedIncentiveType.AmountPerUom };
        var rebates = new Mock<IRebateDataStore>();
        rebates.Setup(x => x.GetRebate("r")).Returns(rebate);
        var products = new Mock<IProductDataStore>();
        products.Setup(x => x.GetProduct("p")).Returns(product);

        var sut = CreateSut(rebates, products);
        var result = sut.Calculate(new CalculateRebateRequest
        {
            RebateIdentifier = "r",
            ProductIdentifier = "p",
            Volume = 1m,
        });

        Assert.False(result.Success);
        rebates.Verify(x => x.StoreCalculationResult(It.IsAny<Rebate>(), It.IsAny<decimal>()), Times.Never);
    }

    [Fact]
    public void Calculate_fails_when_incentive_type_has_no_registered_calculator()
    {
        var rebate = new Rebate { Incentive = (IncentiveType)999 };
        var rebates = new Mock<IRebateDataStore>();
        rebates.Setup(x => x.GetRebate("r")).Returns(rebate);
        var products = new Mock<IProductDataStore>();
        products.Setup(x => x.GetProduct("p")).Returns(new Product());

        var sut = CreateSut(rebates, products);
        var result = sut.Calculate(new CalculateRebateRequest
        {
            RebateIdentifier = "r",
            ProductIdentifier = "p",
            Volume = 1m,
        });

        Assert.False(result.Success);
        rebates.Verify(x => x.StoreCalculationResult(It.IsAny<Rebate>(), It.IsAny<decimal>()), Times.Never);
    }
}
