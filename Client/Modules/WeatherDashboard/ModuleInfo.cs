using Oqtane.Models;
using Oqtane.Modules;

namespace BlazorKit.Application.WeatherDashboard
{
    public class ModuleInfo : IModule
    {
        public ModuleDefinition ModuleDefinition => new ModuleDefinition
        {
            Name = "Weather Dashboard",
            Description = "A weather dashboard visualizing various weather metrics and providing the ability to manage weather data",
            Version = "1.0.1", // make sure this version matches the latest migration class on the server or else it will not be executed
			ServerManagerType = "BlazorKit.Application.Manager.ServerManager, BlazorKit.Application.Server.Oqtane",
			Dependencies = "BlazorKit.Application.Shared.Oqtane",
            PackageName = "BlazorKit.Application" 
        };
    }
}
