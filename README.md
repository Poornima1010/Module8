# Module 8 — Unit Testing with xUnit

Open `Module8_Unit_Testing.sln` in Visual Studio 2026.
The solution contains both projects inside this one Module 8 folder:
- `ShoppingApp`: the DiscountCalculator class being tested.
- `ShoppingApp.Tests`: the xUnit test project.

Restore NuGet packages, open Test > Test Explorer, and choose Run All.
You can also run `dotnet test` from this folder.

The assignment says four scenarios but lists only three. A fourth test for
negative original price is included because the supplied calculator rejects it.
