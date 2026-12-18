using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Oqtane.Databases.Interfaces;
using Oqtane.Migrations;
using BlazorKit.Application.Repository;
using BlazorKit.Application.Migrations.EntityBuilders;

namespace BlazorKit.Application.Migrations
{
    [DbContext(typeof(DatabaseContext))]
    [Migration("BlazorKit.Application.01.00.00.00")]
    public class Initialize : MultiDatabaseMigration
    {
        public Initialize(IDatabase database) : base(database)
        {
        }

        protected override void Up(MigrationBuilder migrationBuilder)
        {
            var WeatherEntityBuilder = new WeatherEntityBuilder(migrationBuilder, ActiveDatabase);
            WeatherEntityBuilder.Create();
            WeatherEntityBuilder.AddIndex("IX_Weather", new[] { "SiteId", "City", "Date" }, true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // not implemented
        }
    }
}
