namespace WeatherForecastMAUI.Models
{
    public class WeatherForecast
    {
        public string Date { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public double Temperature { get; set; }

        public double TempMin { get; set; }
        public double TempMax { get; set; }
        public double WindSpeed { get; set; }
        public int Humidity { get; set; }
        public string Icon { get; set; } = string.Empty;
    }

    public class WeeklyForecast
    {
        public string? City { get; set; }
        public List<WeatherForecast> Daily {  get; set; } = new List<WeatherForecast>();
    }
}