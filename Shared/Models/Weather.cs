using Oqtane.Models;
using System;

namespace BlazorKit.Application.Models
{
    public class Weather : ModelBase
    {
		public int WeatherId { get; set; }
		public int SiteId { get; set; }
		public DateTime Date { get; set; }
		public string City { get; set; }
		public decimal HighTemperature { get; set; }
		public decimal LowTemperature { get; set; }
		public decimal Humidity { get; set; }
		public decimal WindSpeed { get; set; }
		public decimal AirPressure { get; set; }
		public decimal Precipitation { get; set; }
		public string Country { get; set; }
	}
}
