using Xunit;
using TemperatureConverter.Models;

namespace Azure_DevOps_Sample_TemperatureConverter.Tests
{
    public class FahrenheitToCelsiusModelTest
    {
        [Theory]
        [InlineData(32, 0)]
        [InlineData(212, 100)]
        [InlineData(-40, -40)]
        [InlineData(98.6, 37)]
        [InlineData(-459.67, -273.15)]
        [InlineData(68, 20)]
        [InlineData(86, 30)]
        [InlineData(122, 50)]
        [InlineData(50, 10)]
        [InlineData(14, -10)]
        public void TestFahrenheitToCelsius(double fahrenheit, double expectedCelsius)
        {
            var model = new FahrenheitToCelsiusModel
            {
                Fahrenheit = fahrenheit
            };
            model.ConvertToCelsius();

            // Assert
            Assert.Equal(expectedCelsius, model.Result ?? 0, precision: 2);
        }
    }
}