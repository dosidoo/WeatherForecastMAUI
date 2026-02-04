using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Text.Json;
using WeatherForecastMAUI.Models;
using WeatherForecastMAUI.Services;
using Microsoft.Maui.Controls;

namespace WeatherForecastMAUI.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private string city = string.Empty;
        private WeeklyForecast forecast = new WeeklyForecast();
        private string error = string.Empty;

        private readonly WeatherService _weatherService;

        public MainViewModel()
        {
            //API Key in App.xaml
            var apiKey = (string)Application.Current.Resources["OpenWeatherApiKey"];
            _weatherService = new WeatherService(apiKey);

            GetWeatherCommand = new Command(async () => await GetWeather());
        }

        //Properties
        public string City
        {
            get => city;
            set
            {
                if (city == value) return;
                city = value;
                OnPropertyChanged();
            }
        }

        public WeeklyForecast Forecast
        {
            get => forecast;
            set
            {
                if (forecast == value) return;
                forecast = value;
                OnPropertyChanged();
            }
        }

        public string Error
        {
            get => error;
            set
            {
                if (error == value) return;
                error = value;
                OnPropertyChanged();
            }
        }

        public ICommand GetWeatherCommand { get; }

        private WeatherForecast selectedForecast;
        public WeatherForecast SelectedForecast
        {
            get => selectedForecast;
            set
            {
                if (selectedForecast == value) return;
                selectedForecast = value;
                OnPropertyChanged();

                if (value != null)
                    ShowDetail(value);
            }
        }

        //Methods
        private async Task GetWeather()
        {
            if (string.IsNullOrWhiteSpace(City))
            {
                Error = "Ange en stad först.";
                Forecast = new WeeklyForecast();
                return;
            }

            try
            {
                Error = string.Empty;
                Forecast = await _weatherService.GetWeatherAsync(City);
            }
            catch (Exception ex)
            {
                Error = "Kunde inte hämta vädret.";
                Forecast = new WeeklyForecast();
                System.Diagnostics.Debug.WriteLine(ex);
            }
        }

        //Detail Page
        private async void ShowDetail(WeatherForecast forecast)
        {
            SelectedForecast = null;

            var json = JsonSerializer.Serialize(forecast);

            await Shell.Current.GoToAsync($"///ForecastDetailPage?forecast={Uri.EscapeDataString(json)}");
        }

        //INotifyPropertyChanged
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
