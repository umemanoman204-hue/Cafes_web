using InventoryPOS.Models;
using Xunit;

namespace InventoryPOS.Tests
{
    public class ProductTests
    {
        [Fact]
        public void IsLowStock_ReturnsTrue_WhenStockAtOrBelowThreshold()
        {
            // Arrange
            var product = new Product
            {
                Name = "Cooking Oil 1L",
                SKU = "GRO-002",
                Price = 4.50m,
                StockQty = 3,
                LowStockThreshold = 5,
                CategoryId = 3
            };

            // Act
            var result = product.IsLowStock;

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void IsLowStock_ReturnsFalse_WhenStockAboveThreshold()
        {
            // Arrange
            var product = new Product
            {
                Name = "Mineral Water 1L",
                SKU = "BEV-002",
                Price = 1.00m,
                StockQty = 60,
                LowStockThreshold = 15,
                CategoryId = 1
            };

            // Act
            var result = product.IsLowStock;

            // Assert
            Assert.False(result);
        }
    }
}