using Microsoft.JSInterop;
using System.Threading.Tasks;

namespace BlazorKit.Application.WeatherDashboard
{
    public class Interop
    {
        private readonly IJSRuntime _jsRuntime;

        public Interop(IJSRuntime jsRuntime)
        {
            _jsRuntime = jsRuntime;
        }

        public async Task CreateChart(string divid, string type, string[] labels, object[] datasets, object options)
        {
            try
            {
                await _jsRuntime.InvokeVoidAsync(
                    "BlazorKit.Application.createChart",
                    divid, (object) type, labels, (object) datasets, options);
            }
            catch
            {
                // handle exception
            }
        }

		public async Task CreateGauge(string divid, decimal min, decimal max, decimal value, object options)
		{
			try
			{
				await _jsRuntime.InvokeVoidAsync(
					"BlazorKit.Application.createGauge",
					divid, min, max, value, options);
			}
			catch
			{
				// handle exception
			}
		}
	}
}

