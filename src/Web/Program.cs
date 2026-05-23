using Microsoft.eShopWeb.Web.Configuration;

var builder = WebApplication.CreateBuilder(args);

DatabaseConfiguration.ConfigureDatabase(builder);

HealthCheckConfiguration.ConfigureHealthChecks(
    builder.Services);

var app = builder.Build();

MiddlewareConfiguration.ConfigureMiddleware(app);

app.Run();
