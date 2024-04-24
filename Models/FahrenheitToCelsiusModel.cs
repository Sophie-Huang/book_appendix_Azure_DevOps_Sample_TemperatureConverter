namespace TemperatureConverter.Models
{
    public class FahrenheitToCelsiusModel
    {
        // 華氏溫度
        public double Fahrenheit { get; set; }

        // 轉換結果
        public double? Result { get; set; }

        // 轉換方法
        public void ConvertToCelsius()
        {
            Result = (Fahrenheit - 32) * 5.0 / 9.0;
        }
    }
}