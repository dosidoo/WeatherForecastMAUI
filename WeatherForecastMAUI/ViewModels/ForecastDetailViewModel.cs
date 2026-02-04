using WeatherForecastMAUI.Models;

namespace WeatherForecastMAUI.ViewModels;

public class ForecastDetailViewModel
{
    public string City { get; }
    public string Date { get; }
    public string Description { get; }
    public double Temperature { get; }
    public double TempMin { get; }
    public double TempMax { get; }
    public double WindSpeed { get; }
    public int Humidity { get; }
    public string IconUrl { get; }

    public ForecastDetailViewModel(WeatherForecast forecast)
    {
        City = forecast.City;
        Date = forecast.Date;
        Description = forecast.Description;
        Temperature = forecast.Temperature;
        TempMin = forecast.TempMin;
        TempMax = forecast.TempMax;
        WindSpeed = forecast.WindSpeed;
        Humidity = forecast.Humidity;

        IconUrl = $"https://openweathermap.org/img/wn/{forecast.Icon}@2x.png";
    }
}
