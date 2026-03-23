using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services.Incentives;

public class IncentiveCalculatorRegistry
{
    private readonly IReadOnlyDictionary<IncentiveType, IIncentiveCalculator> _calculators;

    public IncentiveCalculatorRegistry(IEnumerable<IIncentiveCalculator> calculators)
    {
        ArgumentNullException.ThrowIfNull(calculators);
        _calculators = calculators.ToDictionary(c => c.HandledIncentive);
    }

    public bool TryGetCalculator(
        IncentiveType incentiveType,
        [NotNullWhen(true)] out IIncentiveCalculator? calculator) =>
        _calculators.TryGetValue(incentiveType, out calculator);
}
