namespace TemperatureConverter.Models
{
    public class CelsiusToFahrenheitModel
    {
        // 攝氏溫度
        public double Celsius { get; set; }

        // 轉換結果
        public double? Result { get; set; }

        // 轉換方法
        public void ConvertToFahrenheit()
        {
            Result = Celsius * 9.0 / 5.0 + 32;
        }
    }
}