using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Data;

public class ProductDataStore : IProductDataStore
{
    public Product? GetProduct(string productIdentifier)
    {
        // Stub: datos de ejemplo alineados con RebateDataStore para `dotnet run`.
        if (string.Equals(productIdentifier, "product-1", StringComparison.OrdinalIgnoreCase))
        {
            return new Product
            {
                Identifier = productIdentifier,
                Price = 100m,
                SupportedIncentives = SupportedIncentiveType.FixedRateRebate,
            };
        }

        if (string.Equals(productIdentifier, "product-cash", StringComparison.OrdinalIgnoreCase))
        {
            return new Product
            {
                Identifier = productIdentifier,
                SupportedIncentives = SupportedIncentiveType.FixedCashAmount,
            };
        }

        if (string.Equals(productIdentifier, "product-uom", StringComparison.OrdinalIgnoreCase))
        {
            return new Product
            {
                Identifier = productIdentifier,
                SupportedIncentives = SupportedIncentiveType.AmountPerUom,
            };
        }

        return null;
    }
}
