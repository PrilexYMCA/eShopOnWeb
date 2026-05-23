using Ardalis.ListStartupServices;

namespace Microsoft.eShopWeb.Web.Configuration;

public static class MiddlewareConfiguration
{
    public static void ConfigureMiddleware(
        WebApplication app)
    {
        if (app.Environment.IsDevelopment() ||
            app.Environment.EnvironmentName == "Docker")
        {
            ConfigureDevelopment(app);
        }
        else
        {
            ConfigureProduction(app);
        }
    }

    private static void ConfigureDevelopment(
        WebApplication app)
    {
        app.UseDeveloperExceptionPage();
        app.UseShowAllServicesMiddleware();
        app.UseMigrationsEndPoint();
        app.UseWebAssemblyDebugging();
    }

    private static void ConfigureProduction(
        WebApplication app)
    {
        app.UseExceptionHandler("/Error");
        app.UseHsts();
    }
}
