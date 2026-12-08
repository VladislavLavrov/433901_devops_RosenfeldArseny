using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();

// Встроенные метрики ASP.NET Core (.NET 8) и экспорт в Prometheus.
builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource.AddService("calculator-15"))
    .WithMetrics(metrics => metrics
        .AddMeter("Microsoft.AspNetCore.Hosting",
                  "Microsoft.AspNetCore.Server.Kestrel",
                  "Microsoft.AspNetCore.Http.Connections",
                  "Calculator15")
        .AddView("http.server.request.duration",
            new ExplicitBucketHistogramConfiguration
            {
                Boundaries = new double[] { 0.005, 0.01, 0.025, 0.05, 0.1,
                    0.25, 0.5, 0.75, 1, 2.5, 5, 10 }
            })
        .AddPrometheusExporter());

var app = builder.Build();
if (!app.Environment.IsDevelopment())
    app.UseExceptionHandler("/Calculator/Error");

// Порт 5016 доступен внутри Docker; порт 5015 обслуживает интерфейс.
// Не перенаправляем HTTP на HTTPS: TLS здесь не настроен.
app.Use(async (context, next) =>
{
    var internalPort = context.Connection.LocalPort == 5016;
    var internalPath = context.Request.Path.StartsWithSegments("/metrics") ||
                       context.Request.Path.StartsWithSegments("/demo");
    if (internalPort != internalPath)
    {
        context.Response.StatusCode = 404;
        return;
    }
    await next();
});
app.UseStaticFiles();
app.UseRouting();
app.MapControllerRoute("default", "{controller=Calculator}/{action=Index}/{id?}");
app.MapGet("/healthz", () => Results.Ok("OK"));
app.MapPrometheusScrapingEndpoint();

// Управляемая демонстрация HTTP 500 и задержки, только на внутреннем порту.
if (app.Configuration.GetValue<bool>("Demo:Enabled"))
{
    app.MapGet("/demo/error", () => Results.StatusCode(500));
    app.MapGet("/demo/slow", async (CancellationToken ct) =>
    {
        await Task.Delay(900, ct);
        return Results.Ok("Slow response");
    });
}
app.Run();
