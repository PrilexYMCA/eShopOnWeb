using Azure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.eShopWeb.Infrastructure.Data;
using Microsoft.eShopWeb.Infrastructure.Identity;

namespace Microsoft.eShopWeb.Web.Configuration;

public static class DatabaseConfiguration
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
            ConfigureProductionDatabase(builder);
        }
    }

    private static void ConfigureProductionDatabase(
        WebApplicationBuilder builder)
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
