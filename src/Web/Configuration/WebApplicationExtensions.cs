using Ardalis.ListStartupServices;
using Azure.Identity;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Microsoft.eShopWeb.Infrastructure.Data;
using Microsoft.eShopWeb.Infrastructure.Identity;

namespace Microsoft.eShopWeb.Web.Configuration;

public static class WebApplicationExtensions
{
    public static void ConfigureDatabase(
        WebApplicationBuilder builder)
    {
        if (builder.Environment.IsDevelopment() ||
            builder.Environment.EnvironmentName == "Docker")
        {
            Infrastructure.Dependencies.ConfigureServices(
                builder.Configuration,
                builder.Services);
        }
        else
        {
            var credential = new ChainedTokenCredential(
                new AzureDeveloperCliCredential(),
                new DefaultAzureCredential());

            builder.Configuration.AddAzureKeyVault(
                new Uri(builder.Configuration["AZURE_KEY_VAULT_ENDPOINT"] ?? ""),
                credential);

            builder.Services.AddDbContext<CatalogContext>(c =>
            {
                var connectionString =
                    builder.Configuration[
                        builder.Configuration["AZURE_SQL_CATALOG_CONNECTION_STRING_KEY"] ?? ""];

                c.UseSqlServer(connectionString,
                    sqlOptions => sqlOptions.EnableRetryOnFailure());
            });

            builder.Services.AddDbContext<AppIdentityDbContext>(options =>
            {
                var connectionString =
                    builder.Configuration[
                        builder.Configuration["AZURE_SQL_IDENTITY_CONNECTION_STRING_KEY"] ?? ""];

                options.UseSqlServer(connectionString,
                    sqlOptions => sqlOptions.EnableRetryOnFailure());
            });
        }
    }

    public static void ConfigureAuthentication(
        IServiceCollection services)
    {
        services.AddCookieSettings();

        services.AddAuthentication(
                CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.Cookie.HttpOnly = true;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                options.Cookie.SameSite = SameSiteMode.Lax;
            });
    }

    public static void ConfigureMiddleware(WebApplication app)
    {
        if (app.Environment.IsDevelopment() ||
            app.Environment.EnvironmentName == "Docker")
        {
            app.UseDeveloperExceptionPage();
            app.UseShowAllServicesMiddleware();
            app.UseMigrationsEndPoint();
            app.UseWebAssemblyDebugging();
        }
        else
        {
            app.UseExceptionHandler("/Error");
            app.UseHsts();
        }
    }
}
