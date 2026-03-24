using System.Globalization;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Services;
using Smartwyre.DeveloperTest.Services.Incentives;
using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Runner;

internal static class Program
{
    private static int Main(string[] args)
    {
        var request = TryParseArgs(args) ?? PromptForRequest();
        if (request is null)
        {
            Console.Error.WriteLine("Entrada no válida. Uso: <rebateId> <productId> <volumen> o ejecute sin args para modo interactivo.");
            return 1;
        }

        var service = CreateRebateService();
        var result = service.Calculate(request);

        if (result.Success)
            Console.WriteLine($"Correcto. Importe del reembolso: {result.RebateAmount.ToString(CultureInfo.InvariantCulture)}");
        else
            Console.WriteLine("El cálculo no pudo completarse (validación o tipo no soportado).");

        return result.Success ? 0 : 2;
    }

    private static RebateService CreateRebateService()
    {
        IRebateDataStore rebates = new RebateDataStore();
        IProductDataStore products = new ProductDataStore();
        IIncentiveCalculator[] calculators =
        {
            new FixedCashAmountIncentiveCalculator(),
            new FixedRateRebateIncentiveCalculator(),
            new AmountPerUomIncentiveCalculator(),
        };
        var registry = new IncentiveCalculatorRegistry(calculators);
        return new RebateService(rebates, products, registry);
    }

    private static CalculateRebateRequest? TryParseArgs(string[] args)
    {
        if (args.Length < 3)
            return null;

        if (!decimal.TryParse(args[2], NumberStyles.Any, CultureInfo.InvariantCulture, out var volume))
            return null;

        return new CalculateRebateRequest
        {
            RebateIdentifier = args[0],
            ProductIdentifier = args[1],
            Volume = volume,
        };
    }

    private static CalculateRebateRequest? PromptForRequest()
    {
        Console.WriteLine("Calculadora de reembolsos — introduzca los valores.");
        Console.Write("Identificador de reembolso: ");
        var rebateId = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(rebateId))
            return null;

        Console.Write("Identificador de producto: ");
        var productId = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(productId))
            return null;

        Console.Write("Volumen: ");
        var volStr = Console.ReadLine();
        if (!decimal.TryParse(volStr, NumberStyles.Any, CultureInfo.InvariantCulture, out var volume))
            return null;

        return new CalculateRebateRequest
        {
            RebateIdentifier = rebateId.Trim(),
            ProductIdentifier = productId.Trim(),
            Volume = volume,
        };
    }
}
