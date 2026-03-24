# Smartwyre Developer Test Instructions

You have been selected to complete our candidate coding exercise. Please follow the directions in this readme.

Clone, **DO NOT FORK**, this repository to your account on the online Git resource of your choosing (GitHub, BitBucket, GitLab, etc.). Your solution should retain previous commit history and you should utilize best practices for committing your changes to the repository.

You are welcome to use whatever tools you normally would when coding — including documentation, libraries, frameworks, or AI tools (such as ChatGPT or Copilot).

However, it is important that you fully understand your solution. As part of the interview process, we will review your code with you in detail. You should be able to:

- Explain the design choices you made.
- Walk us through how your solution works.
- Make modifications or extensions to your code during the review.

Please note: if your submission appears to have been generated entirely by an AI agent or another third party, without your own understanding or contribution, it will not meet our evaluation criteria.

# The Exercise

In the 'RebateService.cs' file you will find a method for calculating a rebate. At a high level the steps for calculating a rebate are:

 1. Lookup the rebate that the request is being made against.
 2. Lookup the product that the request is being made against.
 2. Check that the rebate and request are valid to calculate the incentive type rebate.
 3. Store the rebate calculation.

What we'd like you to do is refactor the code with the following things in mind:

 - Adherence to SOLID principles
 - Testability
 - Readability
 - Currently there are 3 known incentive types. In the future the business will want to add many more incentive types. Your solution should make it easy for developers to add new incentive types in the future.

We’d also like you to 
 - Add some unit tests to the Smartwyre.DeveloperTest.Tests project to show how you would test the code that you’ve produced 
 - Run the RebateService from the Smartwyre.DeveloperTest.Runner console application accepting inputs (either via command line arguments or via prompts is fine)

The only specific "rules" are:

- The solution must build
- All tests must pass

You are free to use any frameworks/NuGet packages that you see fit. You should plan to spend around 1 hour completing the exercise.

Feel free to use code comments to describe your changes. You are also welcome to update this readme with any important details for us to consider.

Once you have completed the exercise either ensure your repository is available publicly or contact the hiring manager to set up a private share.

---

## Implementation notes (this fork)

- **SOLID / extensibility**: Each `IncentiveType` is handled by an `IIncentiveCalculator` implementation. New types = new class + register it in `IncentiveCalculatorRegistry` (e.g. where the Runner builds the calculator array).
- **DIP / testing**: `RebateService` depends on `IRebateDataStore`, `IProductDataStore`, and the registry; stores are mocked in tests (Moq).
- **Runner**: `Smartwyre.DeveloperTest.Runner` — args: `rebateId productId volume`, or run with no args for interactive prompts.
- **Result**: `CalculateRebateResult` includes `RebateAmount` when `Success` is true (for CLI output and tests).
- **SDK**: Projects target **.NET 10** (`net10.0`). Install [.NET SDK 10](https://dotnet.microsoft.com/download/dotnet/10.0) or run `winget install Microsoft.DotNet.SDK.10`. If you use the [install script](https://learn.microsoft.com/dotnet/core/tools/dotnet-install-script) into `%USERPROFILE%\.dotnet`, put that folder **before** `C:\Program Files\dotnet` on your `PATH` (or invoke `%USERPROFILE%\.dotnet\dotnet.exe` directly) so the CLI picks SDK 10.

### Stub stores and demo IDs (why some values are hardcoded)

The exercise template ships with **`RebateDataStore`** and **`ProductDataStore`** as stubs (no real database). The brief asks you to **run the service from the Runner** with CLI args or prompts. If those stubs return only empty defaults, **every real request fails validation** (e.g. zero price, no supported incentive flags), so the console would *always* print a failure even though the refactor is correct.

To satisfy “run from the console” in a way that is **easy to verify by eye**, this submission adds a **small, explicit set of demo identifiers** inside the stub implementations. They are **not** business rules: they are **sample rows** the same way “code removed for brevity” implied placeholder data. In production you would replace the stubs with real persistence; the **domain logic** lives in `RebateService` and the incentive calculators, which stay free of those string literals.

**Why document this here (README only):** reviewers and future you should see **one place** that explains what those literals are for, so it does not look like hidden magic or production config. **Unit tests** do not depend on these IDs—they use mocks and controlled objects (`RebateServiceTests`, `IncentiveCalculatorTests`).

**Demo pairs** (case-insensitive ids):

| Rebate id    | Product id   | Volume | Outcome (illustrative) |
|-------------|--------------|--------|-------------------------|
| `rebate-1`  | `product-1`  | `10`   | Fixed rate: 100 × 0.1 × 10 = **100** |
| `rebate-cash` | `product-cash` | any positive volume | Fixed cash: **25** |
| `rebate-uom` | `product-uom` | `10` | Amount per UOM: 3 × 10 = **30** |

Example:

```bash
dotnet run --project Smartwyre.DeveloperTest.Runner -- rebate-1 product-1 10
```

Any other id returns no rebate/product from the stubs (lookup “not found”), and the service reports failure—as expected for unknown data.
