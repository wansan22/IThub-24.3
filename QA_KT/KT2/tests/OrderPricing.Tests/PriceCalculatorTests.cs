using Microsoft.VisualStudio.TestTools.UnitTesting;
using OrderPricing;

namespace OrderPricing.Tests;

[TestClass]
public class PriceCalculatorTests
{
    [TestMethod]
    public void RegularOrder_1000WithoutLoyalty_TotalIs1300()
    {
        // Arrange: данные и ожидание, рассчитанное по требованиям.
        decimal subtotal = 1000m;
        decimal expected = 1300m;

        // Act: один вызов проверяемого поведения.
        decimal actual = PriceCalculator.CalculateTotal(subtotal, false, false);

        // Assert: сравнение ожидания и результата.
        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void SubtotalExactly5000_AppliesFivePercentDiscount()
    {
        decimal subtotal = 5000m;
        var loyality = false;
        var delivery = false;
        var expected = 4750m;

        var actual = PriceCalculator.CalculateTotal(subtotal,loyality,delivery);
        
        Assert.AreEqual(expected,actual);
    }
      [TestMethod]
    public void LoyaltyCard_LowSubtotal_AppliesTenPercentDiscount()
    {
        decimal subtotal = 1000m;
        decimal expected = 1200m;
        decimal actual = PriceCalculator.CalculateTotal(subtotal, true, false);
        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void LoyaltyCard_SubtotalOver5000_AppliesOnlyBiggestDiscount()
    {
        decimal subtotal = 6000m;
        decimal expected = 5400m;
        decimal actual = PriceCalculator.CalculateTotal(subtotal, true, false);
        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void SubtotalJustBelow5000_NoDiscount()
    {
        decimal subtotal = 4999m;
        decimal expected = 4999m;
        decimal actual = PriceCalculator.CalculateTotal(subtotal, false, false);
        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void SubtotalExactly4000_FreeStandardDelivery()
    {
        decimal subtotal = 4000m;
        decimal expected = 4000m;
        decimal actual = PriceCalculator.CalculateTotal(subtotal, false, false);
        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void SubtotalJustBelow4000_PaysDelivery()
    {
        decimal subtotal = 3999m;
        decimal expected = 4299m;
        decimal actual = PriceCalculator.CalculateTotal(subtotal, false, false);
        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void ExpressDelivery_HighSubtotal_AlwaysCosts500()
    {
        decimal subtotal = 5000m;
        decimal expected = 5250m;
        decimal actual = PriceCalculator.CalculateTotal(subtotal, false, true);
        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void ExpressDelivery_LowSubtotal_Adds500()
    {
        decimal subtotal = 3000m;
        decimal expected = 3500m;
        decimal actual = PriceCalculator.CalculateTotal(subtotal, false, true);
        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void SubtotalZero_PaysOnlyDelivery()
    {
        decimal subtotal = 0m;
        decimal expected = 300m;
        decimal actual = PriceCalculator.CalculateTotal(subtotal, false, false);
        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void SubtotalExactly100000_ValidAndCalculates()
    {
        decimal subtotal = 100000m;
        decimal expected = 95000m;
        decimal actual = PriceCalculator.CalculateTotal(subtotal, false, false);
        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void NegativeSubtotal_ThrowsException()
    {
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => 
            PriceCalculator.CalculateTotal(-1m, false, false));
    }

    [TestMethod]
    public void SubtotalOverLimit_ThrowsException()
    {
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => 
            PriceCalculator.CalculateTotal(100001m, false, false));
    }

    [TestMethod]
    public void RoundingAwayFromZero_CalculatesCorrectly()
    {
        decimal subtotal = 1234.56m;
        decimal expected = 1411.10m;
        decimal actual = PriceCalculator.CalculateTotal(subtotal, true, false);
        Assert.AreEqual(expected, actual);
    }

}

