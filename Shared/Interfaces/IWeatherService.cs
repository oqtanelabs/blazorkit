using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BlazorKit.Application.Models;

namespace BlazorKit.Application.Services
{
    public interface IWeatherService 
    {
		Task<List<Weather>> GetWeatherListAsync(int SiteId, DateTime From, DateTime To, string City);

        Task<List<string>> GetCitiesAsync(int SiteId);
        
		Task<Weather> GetWeatherAsync(int WeatherId);

		Task<Weather> AddWeatherAsync(Weather Weather);

		Task<Weather> UpdateWeatherAsync(Weather Weather);

		Task DeleteWeatherAsync(int WeatherId);

		Task InitializeWeatherAsync(int SiteId);
	}
}
