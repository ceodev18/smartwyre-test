namespace Smartwyre.DeveloperTest.Types;

/// <summary>
/// Result of applying a single incentive-type calculation strategy.
/// </summary>
public readonly struct IncentiveCalculationResult
{
    public bool Success { get; }

    public decimal Amount { get; }

    public IncentiveCalculationResult(bool success, decimal amount)
    {
        Success = success;
        Amount = amount;
    }

    public static IncentiveCalculationResult Failed() => new(false, 0m);

    public static IncentiveCalculationResult Ok(decimal amount) => new(true, amount);
}
