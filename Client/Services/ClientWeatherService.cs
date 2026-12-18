using System;
using Oqtane.Services;
using Oqtane.Shared;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using BlazorKit.Application.Models;

namespace BlazorKit.Application.Services
{

    public class ClientWeatherService : ServiceBase, IWeatherService
    {
        public ClientWeatherService(HttpClient http, SiteState siteState) : base(http, siteState) { }

        private string Apiurl => CreateApiUrl("Weather");

        public async Task<List<Weather>> GetWeatherListAsync(int SiteId, DateTime From, DateTime To, string City)
        {
            return await GetJsonAsync<List<Weather>>($"{Apiurl}?siteid={SiteId}&from={From:yyyy-MM-dd}&to={To:yyyy-MM-dd}&city={City}", Enumerable.Empty<Weather>().ToList());
        }

        public async Task<List<string>> GetCitiesAsync(int SiteId)
        {
            return await GetJsonAsync<List<string>>($"{Apiurl}/cities?siteid={SiteId}", Enumerable.Empty<string>().ToList());
        }
        
		public async Task<Weather> GetWeatherAsync(int WeatherId)
		{
			return await GetJsonAsync<Weather>($"{Apiurl}/{WeatherId}");
		}

		public async Task<Weather> AddWeatherAsync(Weather Weather)
		{
			return await PostJsonAsync<Weather>(Apiurl, Weather);
		}

		public async Task<Weather> UpdateWeatherAsync(Weather Weather)
		{
			return await PutJsonAsync<Weather>($"{Apiurl}/{Weather.WeatherId}", Weather);
		}

		public async Task DeleteWeatherAsync(int WeatherId)
		{
			await DeleteAsync($"{Apiurl}/{WeatherId}");
		}

		public async Task InitializeWeatherAsync(int SiteId)
		{
			await PostStringAsync($"{Apiurl}/initialize?siteid={SiteId}");
		}
	}
}
