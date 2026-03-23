using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Data;

public class RebateDataStore : IRebateDataStore
{
    public Rebate? GetRebate(string rebateIdentifier)
    {
        // Stub: en producción iría a base de datos. Para probar la consola:
        // rebate-1 → FixedRateRebate al 10 % (combinar con product-1 y volumen > 0).
        if (string.Equals(rebateIdentifier, "rebate-1", StringComparison.OrdinalIgnoreCase))
        {
            return new Rebate
            {
                Identifier = rebateIdentifier,
                Incentive = IncentiveType.FixedRateRebate,
                Percentage = 0.1m,
            };
        }

        if (string.Equals(rebateIdentifier, "rebate-cash", StringComparison.OrdinalIgnoreCase))
        {
            return new Rebate
            {
                Identifier = rebateIdentifier,
                Incentive = IncentiveType.FixedCashAmount,
                Amount = 25m,
            };
        }

        if (string.Equals(rebateIdentifier, "rebate-uom", StringComparison.OrdinalIgnoreCase))
        {
            return new Rebate
            {
                Identifier = rebateIdentifier,
                Incentive = IncentiveType.AmountPerUom,
                Amount = 3m,
            };
        }

        return null;
    }

    public void StoreCalculationResult(Rebate account, decimal rebateAmount)
    {
        // Update account in database, code removed for brevity
    }
}
