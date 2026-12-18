using BlazorKit.Application.Models;
using BlazorKit.Application.Repository;
using Microsoft.Extensions.DependencyInjection;
using Oqtane.Infrastructure;
using Oqtane.Models;
using Oqtane.Providers;
using Oqtane.Repository;
using System;
using System.IO;
using System.Threading.Tasks;

namespace BlazorKit.Application.SiteTasks
{
    public class ImportWeatherTask : SiteTaskBase
    {
        public override async Task<string> ExecuteTaskAsync(IServiceProvider provider, Site site, string parameters)
        {
            string log = "";

            if (!string.IsNullOrEmpty(parameters))
            {
                var fileId = int.Parse(parameters);

                var fileRepository = provider.GetRequiredService<IFileRepository>();
				var storageProviderFactory = provider.GetRequiredService<IStorageProviderFactory>();
				var weatherRepository = provider.GetRequiredService<IWeatherRepository>();

				var file = fileRepository.GetFile(fileId);
                if (file != null && file.Folder.SiteId == site.SiteId)
                {
                    log += $"Importing Weather From {file.Name}<br />";

					var success = true;
					int rows = 0;
					var folderProvider = storageProviderFactory.GetProvider(file.Folder);
					if (await folderProvider.FileExistsAsync(file.Folder, file.Name))
					{
						try
						{
							string row = "";
							using (var reader = new StreamReader(await folderProvider.GetFileStreamAsync(file)))
							{
								// header row
								if (reader.Peek() > -1)
								{
									row = reader.ReadLine();
								}

								if (!string.IsNullOrEmpty(row.Trim()))
								{
									var header = row.Replace("\"", "").Split('\t');
									if (header[0].Trim() != "City" || header.Length != 8)
									{
										log += "Weather Import File Is Not In Correct Format. Please Use Template Provided.<br />";
										success = false;
									}

									if (success)
									{
										// detail rows
										while (reader.Peek() > -1)
										{
											row = reader.ReadLine();

											if (!string.IsNullOrEmpty(row.Trim()))
											{
												var values = row.Replace("\"", "").Split('\t');

												if (values.Length == 8)
												{
													rows++;

													var weather = weatherRepository.GetWeather(site.SiteId, DateTime.Parse(values[1]), values[0]);
													if (weather == null)
													{
														weather = new Weather();
														weather.SiteId = site.SiteId;
														weather.City = values[0];
														weather.Date = DateTime.Parse(values[1]);
														weather.HighTemperature = decimal.Parse(values[2]);
														weather.LowTemperature = decimal.Parse(values[3]);
														weather.Humidity = decimal.Parse(values[4]);
														weather.WindSpeed = decimal.Parse(values[5]);
														weather.AirPressure = decimal.Parse(values[6]);
														weather.Precipitation = decimal.Parse(values[7]);
														weatherRepository.AddWeather(weather);
													}
													else
													{
														weather.HighTemperature = decimal.Parse(values[2]);
														weather.LowTemperature = decimal.Parse(values[3]);
														weather.Humidity = decimal.Parse(values[4]);
														weather.WindSpeed = decimal.Parse(values[5]);
														weather.AirPressure = decimal.Parse(values[6]);
														weather.Precipitation = decimal.Parse(values[7]);
														weatherRepository.UpdateWeather(weather);
													}
												}
											}
										}
									}
								}
								else
								{
									success = false;
									log += "Weather Import File Contains No Header Row<br />";
								}
							}

							log += $"{rows} Rows Processed<br />";
						}
						catch (Exception ex)
						{
							success = false;
							log += $"Error Importing Weather Import File {file.Folder.Path}{file.Name}: {ex.Message}<br />";
						}
					}
					else
					{
						success = false;
						log += $"Weather Import File Does Not Exist {file.Folder.Path}{file.Name}<br />";
					}
                }
                else
                {
                    log += $"Import Weather FileId {fileId} Does Not Exist Or Does Not Belong To Site {site.SiteId}<br />";
                }
            }

            return log;
        }
    }
}
