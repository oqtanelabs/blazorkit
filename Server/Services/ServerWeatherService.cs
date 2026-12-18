using BlazorKit.Application.Models;
using BlazorKit.Application.Repository;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using Oqtane.Enums;
using Oqtane.Infrastructure;
using Oqtane.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BlazorKit.Application.Services
{
    public class ServerWeatherService : IWeatherService
    {
		private readonly IWeatherRepository _WeatherRepository;
		private readonly IWebHostEnvironment _environment;
		private readonly ILogManager _logger;

		public ServerWeatherService(IWeatherRepository WeatherRepository, IWebHostEnvironment environment, ILogManager logger)
		{
			_WeatherRepository = WeatherRepository;
			_environment = environment;
			_logger = logger;
		}

		public Task<List<Weather>> GetWeatherListAsync(int SiteId, DateTime From, DateTime To, string City)
		{
			return Task.FromResult(_WeatherRepository.GetAllWeather(SiteId, From, To, City).ToList());
		}

        public Task<List<string>> GetCitiesAsync(int SiteId)
        {
            return Task.FromResult(_WeatherRepository.GetWeatherCities(SiteId).ToList());
        }
        
		public Task<Weather> GetWeatherAsync(int WeatherId)
		{
			return Task.FromResult(_WeatherRepository.GetWeather(WeatherId));
		}

		public Task<Weather> AddWeatherAsync(Weather Weather)
		{
			Weather = _WeatherRepository.AddWeather(Weather);
			_logger.Log(LogLevel.Information, this, LogFunction.Create, "Weather Added {Weather}", Weather);
			return Task.FromResult(Weather);
		}

		public Task<Weather> UpdateWeatherAsync(Weather Weather)
		{
			Weather = _WeatherRepository.UpdateWeather(Weather);
			_logger.Log(LogLevel.Information, this, LogFunction.Update, "Weather Updated {Weather}", Weather);
			return Task.FromResult(Weather);
		}

		public Task DeleteWeatherAsync(int WeatherId)
		{
			_WeatherRepository.DeleteWeather(WeatherId);
			_logger.Log(LogLevel.Information, this, LogFunction.Delete, "Weather Deleted {WeatherId}", WeatherId);
			return Task.CompletedTask;
		}

		public Task InitializeWeatherAsync(int SiteId)
		{
			// populate seed weather
			var lines = System.IO.File.ReadLines($"{_environment.WebRootPath}/weather.txt");
			foreach (var line in lines)
			{
				var cols = line.Split('\t');
				if (cols.Length == 8)
				{
					var weather = new Weather();
					weather.SiteId = SiteId;
					weather.City = cols[0];
					weather.Date = DateTime.Parse(cols[1]);
					weather.HighTemperature = decimal.Parse(cols[2]);
					weather.LowTemperature = decimal.Parse(cols[3]);
					weather.Humidity = decimal.Parse(cols[4]);
					weather.WindSpeed = decimal.Parse(cols[5]);
					weather.AirPressure = decimal.Parse(cols[6]);
					weather.Precipitation = decimal.Parse(cols[7]);
					_WeatherRepository.AddWeather(weather);
				}
			}
			_logger.Log(LogLevel.Information, this, LogFunction.Create, "Weather Initialized For Site {SiteId}", SiteId);
			return Task.CompletedTask;
		}
	}
}
