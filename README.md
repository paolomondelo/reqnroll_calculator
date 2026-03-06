# ReqNRoll Calculator – BDD Exercise

## Run the scenario

From the project folder:

```bash
dotnet restore
dotnet test
```

To run with verbose output:

```bash
dotnet test --logger "console;verbosity=detailed"
```

## Project layout

- **Calculator.cs** – Calculator class (given).
- **Features/Calculator.feature** – Gherkin feature and scenario.
- **StepDefinitions/CalculatorStepDefinitions.cs** – Step definitions with FluentAssertions.

## Notes

- If `dotnet restore` fails with NU1301 (signature verification), run it from your dev machine or adjust NuGet/config as needed.
- Requires [.NET 8 SDK](https://dotnet.microsoft.com/download) (or change `TargetFramework` in the `.csproj`).
