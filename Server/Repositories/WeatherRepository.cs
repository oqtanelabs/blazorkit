using Microsoft.EntityFrameworkCore;
using Oqtane.Modules;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BlazorKit.Application.Repository
{
    public interface IWeatherRepository
    {
        IEnumerable<Models.Weather> GetAllWeather(int SiteId, DateTime From, DateTime To, string City);
        IEnumerable<string> GetWeatherCities(int SiteId);
        Models.Weather GetWeather(int WeatherId);
		Models.Weather GetWeather(int SiteId, DateTime Date, string City);
		Models.Weather AddWeather(Models.Weather Weather);
        Models.Weather UpdateWeather(Models.Weather Weather);
        void DeleteWeather(int WeatherId);
    }

    public class WeatherRepository : IWeatherRepository, ITransientService
    {
        private readonly IDbContextFactory<DatabaseContext> _factory;

        public WeatherRepository(IDbContextFactory<DatabaseContext> factory)
        {
            _factory = factory;
        }

        public IEnumerable<Models.Weather> GetAllWeather(int SiteId, DateTime From, DateTime To, string City)
        {
            using var db = _factory.CreateDbContext();
            return db.Weather
                .Where(item => item.SiteId == SiteId && item.Date >= From && item.Date <= To && (item.City == City || City == ""))
                .OrderBy(item => item.Date)
                .AsNoTracking()
                .ToList();
        }

        public IEnumerable<string> GetWeatherCities(int SiteId)
        {
            using var db = _factory.CreateDbContext();
            return db.Weather
                .Where(item => item.SiteId == SiteId)
                .Select(item => item.City)
                .Distinct()
                .OrderBy(item => item)
                .AsNoTracking()
                .ToList();
        }

        public Models.Weather GetWeather(int WeatherId)
        {
            using var db = _factory.CreateDbContext();
            return db.Weather
                .AsNoTracking()
                .FirstOrDefault(item => item.WeatherId == WeatherId);
        }

		public Models.Weather GetWeather(int SiteId, DateTime Date, string City)
		{
			using var db = _factory.CreateDbContext();
			return db.Weather
				.AsNoTracking()
				.FirstOrDefault(item => item.SiteId == SiteId && item.Date.Date == Date.Date && item.City == City);
		}
        
        public Models.Weather AddWeather(Models.Weather Weather)
        {
            using var db = _factory.CreateDbContext();
            db.Weather.Add(Weather);
            db.SaveChanges();

            return Weather;
        }

        public Models.Weather UpdateWeather(Models.Weather Weather)
        {
            using var db = _factory.CreateDbContext();
            db.Entry(Weather).State = EntityState.Modified;
            db.SaveChanges();
            return Weather;
        }

        public void DeleteWeather(int WeatherId)
        {
            using var db = _factory.CreateDbContext();
            Models.Weather Weather = db.Weather.Find(WeatherId);
            db.Weather.Remove(Weather);
            db.SaveChanges();
        }
    }
}
