using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using WeatherForecastMAUI.Models;
using WeatherForecastMAUI.Services;

namespace WeatherForecastMAUI.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private string city;
        private WeatherForecast forecast;
        private string error;
        private readonly WeatherService _weatherService;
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
        public WeatherForecast Forecast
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

        public MainViewModel()
        {
            var apiKey = (string)Application.Current.Resources["OpenWeatherApiKey"];
            _weatherService = new WeatherService(apiKey);

            GetWeatherCommand = new Command(async () => await GetWeather());
        }

        private async Task GetWeather()

        {
            if (string.IsNullOrWhiteSpace(City))
            {
                Error = "Ange en stad först.";
                return;
            }

            try
            {
                Error = "";
                Forecast = await _weatherService.GetWeatherAsync(City);
            }
            catch (Exception ex)
            {
                Error = "Kunde inte hämta vädret.";
                System.Diagnostics.Debug.WriteLine(ex);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        void OnPropertyChanged([CallerMemberName] string name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}