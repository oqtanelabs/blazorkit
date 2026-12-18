using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Oqtane.Databases.Interfaces;
using Oqtane.Migrations;
using BlazorKit.Application.Repository;
using BlazorKit.Application.Migrations.EntityBuilders;

namespace BlazorKit.Application.Migrations
{
	// **NOTE: make sure to update the version number in the ModuleInfo.cs file to match the latest migration or else it will not be executed
	
    [DbContext(typeof(DatabaseContext))]
    [Migration("BlazorKit.Application.01.00.01.00")]
    public class AddCountry : MultiDatabaseMigration
    {
        public AddCountry(IDatabase database) : base(database)
        {
        }

        protected override void Up(MigrationBuilder migrationBuilder)
        {
            var WeatherEntityBuilder = new WeatherEntityBuilder(migrationBuilder, ActiveDatabase);
            WeatherEntityBuilder.AddStringColumn("Country", 100, true);
		}

		protected override void Down(MigrationBuilder migrationBuilder)
        {
            // not implemented
        }
    }
}
