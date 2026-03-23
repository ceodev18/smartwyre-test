using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services.Incentives;

/// <summary>
/// Strategy for one <see cref="IncentiveType"/>. Add new incentive types by implementing this interface and registering the calculator.
/// </summary>
public interface IIncentiveCalculator
{
    /// <summary>Incentive kind this strategy handles.</summary>
    IncentiveType HandledIncentive { get; }

    IncentiveCalculationResult Calculate(Rebate rebate, Product? product, CalculateRebateRequest request);
}
