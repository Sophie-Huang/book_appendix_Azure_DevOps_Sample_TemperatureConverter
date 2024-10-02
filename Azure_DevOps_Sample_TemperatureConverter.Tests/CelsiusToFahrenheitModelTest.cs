using Xunit;
using TemperatureConverter.Models;

namespace Azure_DevOps_Sample_TemperatureConverter.Tests
{
    public class CelsiusToFahrenheitModelTest
    {
        [Theory]
        [InlineData(0, 32)]
        [InlineData(100, 212)]
        [InlineData(-40, -40)]
        [InlineData(37, 98.6)]
        [InlineData(-273.15, -459.67)]
        [InlineData(20, 68)]
        [InlineData(30, 86)]
        [InlineData(50, 122)]
        [InlineData(10, 50)]
        [InlineData(-10, 14)]
        public void TestCelsiusToFahrenheit(double celsius, double expectedFahrenheit)
        {
            var model = new CelsiusToFahrenheitModel
            {
                Celsius = celsius
            };
            model.ConvertToFahrenheit();

            // Assert
            Assert.Equal(expectedFahrenheit, model.Result ?? 0, precision: 2);
        }
    }
}