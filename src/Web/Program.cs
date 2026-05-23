using Microsoft.eShopWeb.Web.Configuration;

var builder = WebApplication.CreateBuilder(args);

DatabaseConfiguration.ConfigureDatabase(builder);

HealthCheckConfiguration.ConfigureHealthChecks(
    builder.Services);

var app = builder.Build();

MiddlewareConfiguration.ConfigureMiddleware(app);

app.Run();

//Вніс фінальні зміни до файлу Program.cs, який є точкою входу для веб-додатку. Додав налаштування бази даних, конфігурацію перевірки здоров'я та налаштування проміжного програмного забезпечення. Тепер додаток готовий до запуску.
