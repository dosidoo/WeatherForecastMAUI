using System.Net.Http.Json;
using System.Text.Json.Serialization;
using WeatherForecastMAUI.Models;

namespace WeatherForecastMAUI.Services
{
    public class WeatherService
    {
        private readonly string _apiKey;
        private readonly HttpClient _httpClient = new();

        public WeatherService(string apiKey)
        {
            if (string.IsNullOrWhiteSpace(apiKey))
                throw new ArgumentException("API key cannot be null or empty", nameof(apiKey));

            _apiKey = apiKey;
        }

        public async Task<WeeklyForecast> GetWeatherAsync(string city)
        {
            if (string.IsNullOrWhiteSpace(city))
                throw new ArgumentException("City cannot be empty", nameof(city));

            try
            {
                //1.Get city coordinates
                var coordUrl = $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={_apiKey}&units=metric&lang=sv";
                var coordResponse = await _httpClient.GetFromJsonAsync<OpenWeatherCoordResponse>(coordUrl);

                if (coordResponse == null || coordResponse.Coord == null)
                    throw new Exception("Kunde inte hämta koordinater för staden.");

                double lat = coordResponse.Coord.Lat;
                double lon = coordResponse.Coord.Lon;

                //2.Call API for a 7-day forecast
                var forecastUrl = $"https://api.openweathermap.org/data/2.5/forecast?lat={lat}&lon={lon}&units=metric&appid={_apiKey}&lang=sv";
                var forecastResponse = await _httpClient.GetFromJsonAsync<OpenWeather5DayResponse>(forecastUrl);

                if (forecastResponse == null || forecastResponse.List.Length == 0)
                    throw new Exception("Kunde inte hämta prognosdata.");

                //3.Map response to 7-day Forecast
                var weeklyForecast = new WeeklyForecast
                {
                    City = city,
                    Daily = new List<WeatherForecast>()
                };

                var grouped = forecastResponse.List
                .GroupBy(item => DateTimeOffset.FromUnixTimeSeconds(item.Dt).Date)
                .Take(7);

                foreach (var group in grouped)
                {
                    // Pick the forecast closest to midday for description/icon
                    var midday = group.OrderBy(x =>
                        Math.Abs(DateTimeOffset.FromUnixTimeSeconds(x.Dt).Hour - 12)).First();

                    // Calculate daily min/max temperatures
                    var tempMin = Math.Round(group.Min(x => x.Main.TempMin));
                    var tempMax = Math.Round(group.Max(x => x.Main.TempMax));

                    weeklyForecast.Daily.Add(new WeatherForecast
                    {
                        Date = group.Key.ToString("ddd dd/MM"),
                        Description = midday.Weather.FirstOrDefault()?.Description ?? "",
                        Temperature = Math.Round(midday.Main.Temp),
                        TempMin = tempMin,
                        TempMax = tempMax,
                        WindSpeed = midday.Wind?.Speed ?? 0,
                        Humidity = midday.Main.Humidity,
                        Icon = midday.Weather.FirstOrDefault()?.Icon ?? ""
                    });
                }
                return weeklyForecast;
            }
            catch (HttpRequestException httpEx)
            {
                System.Diagnostics.Debug.WriteLine(httpEx);
                throw new Exception("Fel vid anrop till väder-API.");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                throw;
            }
        }

        //DTOs for https://openweathermap.org/ JSON
        private class OpenWeatherCoordResponse
        {
            public CoordInfo Coord { get; set; } = new CoordInfo();
        }

        private class CoordInfo
        {
            public double Lat { get; set; }
            public double Lon { get; set; }
        }

        private class OpenWeather5DayResponse
        {
            public ForecastItem[] List { get; set; } = Array.Empty<ForecastItem>();
        }
        private class ForecastItem
        {
            [JsonPropertyName("dt")]
            public long Dt { get; set; }

            [JsonPropertyName("main")]
            public MainInfo Main { get; set; } = new();

            [JsonPropertyName("weather")]
            public WeatherInfo[] Weather { get; set; } = Array.Empty<WeatherInfo>();

            [JsonPropertyName("wind")]
            public WindInfo Wind { get; set; } = new();
        }
        private class WindInfo
        {
            [JsonPropertyName("speed")]
            public double Speed { get; set; }

            [JsonPropertyName("deg")]
            public int Deg { get; set; }
        }

        private class MainInfo
        {
            [JsonPropertyName("temp")]
            public double Temp { get; set; }

            [JsonPropertyName("temp_min")]
            public double TempMin { get; set; }

            [JsonPropertyName("temp_max")]
            public double TempMax { get; set; }

            [JsonPropertyName("humidity")]
            public int Humidity { get; set; }
        }

        private class WeatherInfo
        {
            [JsonPropertyName("description")]
            public string Description { get; set; } = string.Empty;

            [JsonPropertyName("icon")]
            public string Icon { get; set; } = string.Empty; 
        }
    }
}
