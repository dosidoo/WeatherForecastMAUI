using System.Net.Http.Json;
using WeatherForecastMAUI.Models;

namespace WeatherForecastMAUI.Services
{
    public class WeatherService
    {
        private readonly string _apiKey;
        private readonly HttpClient _httpClient = new();
        public WeatherService(string apiKey)
        {
            _apiKey = apiKey;
        }
        public async Task<WeatherForecast> GetWeatherAsync(string city)
        {
            string url = $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={_apiKey}&units=metric&lang=sv";
            var response = await _httpClient.GetFromJsonAsync<OpenWeatherResponse>(url);
            return new WeatherForecast
            {
                City = response.Name,
                Description = response.Weather[0].Description,
                Temperature = Math.Round(response.Main.Temp)
            };
        }
        private class OpenWeatherResponse
        {
            public string Name { get; set; } = string.Empty;
            public WeatherInfo[] Weather { get; set; } = Array.Empty<WeatherInfo>();
            public MainInfo Main { get; set; } = new MainInfo();
        }
        private class WeatherInfo { public string Description { get; set; } = string.Empty; }
        private class MainInfo { public double Temp { get; set; } }
    }
}