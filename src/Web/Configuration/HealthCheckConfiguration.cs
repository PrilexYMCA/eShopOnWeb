using Microsoft.eShopWeb.Web.HealthChecks;

namespace Microsoft.eShopWeb.Web.Configuration;

public static class HealthCheckConfiguration
{
    public static void ConfigureHealthChecks(
        IServiceCollection services)
    {
        services
            .AddHealthChecks()
            .AddCheck<ApiHealthCheck>(
                "api_health_check",
                tags: new[] { "apiHealthCheck" })
            .AddCheck<HomePageHealthCheck>(
                "home_page_health_check",
                tags: new[] { "homePageHealthCheck" });
    }
}
