namespace Smartwyre.DeveloperTest.Types;

public class CalculateRebateResult
{
    public bool Success { get; set; }

    /// <summary>Populated when <see cref="Success"/> is true.</summary>
    public decimal RebateAmount { get; set; }
}
