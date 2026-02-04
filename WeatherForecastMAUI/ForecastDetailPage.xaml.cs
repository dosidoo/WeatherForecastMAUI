using System.Text.Json;
using WeatherForecastMAUI.Models;
using WeatherForecastMAUI.ViewModels;

namespace WeatherForecastMAUI;

[QueryProperty(nameof(ForecastJson), "forecast")]
public partial class ForecastDetailPage : ContentPage
{
    public ForecastDetailPage()
    {
        InitializeComponent();
    }

    private string forecastJson;
    public string ForecastJson
    {
        get => forecastJson;
        set
        {
            forecastJson = value;
            if (!string.IsNullOrEmpty(forecastJson))
            {
                var forecast = JsonSerializer.Deserialize<WeatherForecast>(forecastJson);
                BindingContext = new ForecastDetailViewModel(forecast);
            }
        }
    }
}
