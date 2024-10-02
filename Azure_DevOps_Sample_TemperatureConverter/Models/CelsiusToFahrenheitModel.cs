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
            // Result = ACelsius * 9.0 / 5.0 + 32;
            // 上面那行是刻意寫錯的，目的是為了讓編譯器報錯 
            Result = Celsius * 9.0 / 5.0 + 32;
            // 上面那行是刻意寫錯的，目的是為了讓編譯器報錯
            // Result = Celsius * 9.0 / 5.0 + 32;
        }
    }
}