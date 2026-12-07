using _15_Calculator.Data;
using _15_Calculator.Services;
using Microsoft.EntityFrameworkCore;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

string mariadbCS = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");
builder.Services.AddDbContext<CalculatorContext>(options =>
    options.UseMySql(mariadbCS, new MySqlServerVersion(new Version(10, 5, 15))));

builder.Services.AddSingleton<KafkaProducerHandler>();
builder.Services.AddHostedService<KafkaConsumerService>();

// OpenTelemetry: собираем встроенные метрики ASP.NET Core, Kestrel и .NET Runtime.
builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource.AddService(serviceName: "calculator-15"))
    .WithMetrics(meterProviderBuilder =>
    {
        meterProviderBuilder
            .AddMeter(
                "Microsoft.AspNetCore.Hosting",
                "Microsoft.AspNetCore.Server.Kestrel",
                "Microsoft.AspNetCore.Http.Connections",
                "System.Runtime")
            .AddView(
                "http.server.request.duration",
                new ExplicitBucketHistogramConfiguration
                {
                    Boundaries = new double[]
                    {
                        0, 0.005, 0.01, 0.025, 0.05, 0.075, 0.1,
                        0.25, 0.5, 0.75, 1, 2.5, 5, 7.5, 10
                    }
                })
            .AddPrometheusExporter();
    });

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Calculator/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// Метрики доступны только через внутренний Kestrel endpoint 5016.
// Внешний веб-порт приложения 5015 не публикует /metrics.
app.Use(async (context, next) =>
{
    if (context.Request.Path.Equals("/metrics", StringComparison.OrdinalIgnoreCase)
        && context.Connection.LocalPort != 5016)
    {
        context.Response.StatusCode = StatusCodes.Status404NotFound;
        return;
    }

    await next();
});

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Calculator}/{action=Index}/{id?}");

// Endpoint сбора метрик для Prometheus. Запросы к /metrics исключены из HTTP-метрик.
app.MapPrometheusScrapingEndpoint().DisableHttpMetrics();

app.Run();
