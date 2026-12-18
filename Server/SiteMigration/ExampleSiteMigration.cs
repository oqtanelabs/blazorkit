using Microsoft.Extensions.DependencyInjection;
using Oqtane.Infrastructure;    
using Oqtane.Models;
using Oqtane.Repository;
using Oqtane.Shared;
using System;
using System.Collections.Generic;

namespace BlazorKit.Application.SiteMigration
{
	// use the SiteMigration attribute to target your migration at a specific site (based on alias) and/or version
    [SiteMigration("*", "*")]
    public class ExampleSiteMigration : ISiteMigration
    {
        private readonly IServiceProvider _provider;

        public ExampleSiteMigration(IServiceProvider provider)
        {
            _provider = provider;
        }

        void ISiteMigration.Up(Site site, Alias alias)
        {
			// execute some version-specific upgrade logic for the site here such as adding pages, modules, content, etc...
			// note that you need to use IServiceProvider to resolve any services you need for your migrations

			//var siteRepository = _provider.GetRequiredService<ISiteRepository>();
			//site.Name = "My Weather Site";
			//siteRepository.UpdateSite(site);

			//var pageTemplates = new List<PageTemplate>();
			//pageTemplates.Add(new PageTemplate
			//{
			//	Name = "Dashboard",
			//	Parent = "",
			//	Path = "/",
			//	Order = 1,
			//	Icon = "oi oi-home",
			//	IsNavigation = true,
			//	IsPersonalizable = false,
			//	PermissionList = new List<Permission>
			//	{
			//		new Permission(PermissionNames.View, RoleNames.Admin, true),
			//		new Permission(PermissionNames.View, RoleNames.Everyone, true),
			//		new Permission(PermissionNames.Edit, RoleNames.Admin, true)
			//	},
			//	PageTemplateModules = new List<PageTemplateModule>
			//	{
			//		new PageTemplateModule
			//		{
			//			ModuleDefinitionName = typeof(Oqtane.Modules.HtmlText.Index).ToModuleDefinitionName(), Title = "Footer", Pane = "Footer",
			//			PermissionList = new List<Permission>
			//			{
			//				new Permission(PermissionNames.View, RoleNames.Admin, true),
			//				new Permission(PermissionNames.View, RoleNames.Everyone, true),
			//				new Permission(PermissionNames.Edit, RoleNames.Admin, true)
			//			},
			//			Content = $"<div class=\"text-center\">Copyright (c) {DateTime.Now.Year} - All Rights Reserved</div>"
			//		}
			//	}
			//}); 

			//siteRepository.CreatePages(site, pageTemplates, null);
			}

		void ISiteMigration.Down(Site site, Alias alias)
        {
            // not implemented
        }
    }
}
