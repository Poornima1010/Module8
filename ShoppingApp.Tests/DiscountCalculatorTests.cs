using Xunit;
using ShoppingApp;

namespace ShoppingApp.Tests;

public class DiscountCalculatorTests
{
    private readonly DiscountCalculator _calculator = new();

    [Fact]
    public void StandardDiscount_Returns900()
    {
        Assert.Equal(900m, _calculator.CalculateFinalPrice(1000m, 10m));
    }

    [Fact]
    public void ZeroDiscount_ReturnsOriginalPrice()
    {
        Assert.Equal(750m, _calculator.CalculateFinalPrice(750m, 0m));
    }

    [Fact]
    public void DiscountAbove100_ThrowsArgumentException()
    {
        var exception = Assert.Throws<ArgumentException>(
            () => _calculator.CalculateFinalPrice(1000m, 120m));

        Assert.Equal("Discount must be between 0 and 100.", exception.Message);
    }

    // Additional fourth validation case because the assignment says four scenarios
    // but lists only three.
    [Fact]
    public void NegativePrice_ThrowsArgumentException()
    {
        var exception = Assert.Throws<ArgumentException>(
            () => _calculator.CalculateFinalPrice(-100m, 10m));

        Assert.Equal("Price cannot be negative.", exception.Message);
    }
}
