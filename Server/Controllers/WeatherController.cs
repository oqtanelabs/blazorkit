using BlazorKit.Application.Models;
using BlazorKit.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Oqtane.Controllers;
using Oqtane.Enums;
using Oqtane.Extensions;
using Oqtane.Infrastructure;
using Oqtane.Models;
using Oqtane.Shared;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace BlazorKit.Application.Controllers
{
    [Route(ControllerRoutes.ApiRoute)]
    public class WeatherController : ModuleControllerBase
    {
        private readonly IWeatherService _WeatherService;

        public WeatherController(IWeatherService WeatherService, ILogManager logger, IHttpContextAccessor accessor) : base(logger, accessor)
        {
            _WeatherService = WeatherService;
        }

        // GET: api/<controller>?siteid=x&from=yyyy-mm-dd&to=yyyy-mm-dd&city=cityname
        [HttpGet]
		[Authorize(Roles = RoleNames.Registered)]
		public async Task<IEnumerable<Weather>> Get(string siteid, DateTime from, DateTime to, string city)
		{
			int SiteId;
			if (int.TryParse(siteid, out SiteId) && SiteId == HttpContext.GetAlias().SiteId)
			{
				return await _WeatherService.GetWeatherListAsync(SiteId, from, to, city);
			}
			else
			{
				_logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized Weather Get Attempt {SiteId}", siteid);
				HttpContext.Response.StatusCode = (int)HttpStatusCode.Forbidden;
				return null;
			}
		}

        [HttpGet("cities")]
        public async Task<IEnumerable<string>> GetCities(string siteid)
        {
            int SiteId;
            if (int.TryParse(siteid, out SiteId) && SiteId == HttpContext.GetAlias().SiteId)
            {
                return await _WeatherService.GetCitiesAsync(SiteId);
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized Cities Get Attempt {SiteId}", siteid);
                HttpContext.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                return null;
            }
        }

        // GET api/<controller>/5
        [HttpGet("{id}")]
		public async Task<Weather> Get(int id)
		{
			var Weather = await _WeatherService.GetWeatherAsync(id);
			if (Weather != null && Weather.SiteId == HttpContext.GetAlias().SiteId)
			{
				return Weather;
			}
			else
			{
				if (Weather != null)
				{
					_logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized Weather Get Attempt {WeatherId}", id);
					HttpContext.Response.StatusCode = (int)HttpStatusCode.Forbidden;
				}
				else
				{
					HttpContext.Response.StatusCode = (int)HttpStatusCode.NotFound;
				}
				return null;
			}
		}

		// POST api/<controller>
		[HttpPost]
		[Authorize(Roles = RoleNames.Admin)]
		public async Task<Weather> Post([FromBody] Weather Weather)
		{
			if (ModelState.IsValid && Weather.SiteId == HttpContext.GetAlias().SiteId)
			{
				Weather = await _WeatherService.AddWeatherAsync(Weather);
				_logger.Log(LogLevel.Information, this, LogFunction.Create, "Weather Added {Weather}", Weather);
			}
			else
			{
				_logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized Weather Post Attempt {Weather}", Weather);
				HttpContext.Response.StatusCode = (int)HttpStatusCode.Forbidden;
				Weather = null;
			}
			return Weather;
		}

		// PUT api/<controller>/5
		[HttpPut("{id}")]
		[Authorize(Roles = RoleNames.Admin)]
		public async Task<Weather> Put(int id, [FromBody] Weather Weather)
		{
			if (ModelState.IsValid && Weather.SiteId == HttpContext.GetAlias().SiteId && Weather.WeatherId == id && _WeatherService.GetWeatherAsync(Weather.WeatherId) != null)
			{
				Weather = await _WeatherService.UpdateWeatherAsync(Weather);
				_logger.Log(LogLevel.Information, this, LogFunction.Update, "Weather Updated {Weather}", Weather);
			}
			else
			{
				_logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized Weather Put Attempt {Weather}", Weather);
				HttpContext.Response.StatusCode = (int)HttpStatusCode.Forbidden;
				Weather = null;
			}
			return Weather;
		}

		// DELETE api/<controller>/5
		[HttpDelete("{id}")]
		[Authorize(Roles = RoleNames.Admin)]
		public	async Task Delete(int id)
		{
			var Weather = await _WeatherService.GetWeatherAsync(id);
			if (Weather != null && Weather.SiteId == HttpContext.GetAlias().SiteId)
			{
				await _WeatherService.DeleteWeatherAsync(id);
				_logger.Log(LogLevel.Information, this, LogFunction.Delete, "Weather Deleted {WeatherId}", id);
			}
			else
			{
				_logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized Weather Delete Attempt {WeatherId}", id);
				HttpContext.Response.StatusCode = (int)HttpStatusCode.Forbidden;
			}
		}

		// POST api/<controller>
		[HttpPost("initialize")]
		[Authorize(Roles = RoleNames.Admin)]
		public async Task Initialize(int SiteId)
		{
			if (ModelState.IsValid && SiteId == HttpContext.GetAlias().SiteId)
			{
				await _WeatherService.InitializeWeatherAsync(SiteId);
				_logger.Log(LogLevel.Information, this, LogFunction.Create, "Weather Initialized For Site {SiteId}", SiteId);
			}
			else
			{
				_logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized Weather Initialization Attempt {SiteId}", SiteId);
				HttpContext.Response.StatusCode = (int)HttpStatusCode.Forbidden;
			}
		}
	}
}
