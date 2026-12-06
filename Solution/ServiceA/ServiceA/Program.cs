using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHealthChecks()
    .AddRedis(
    redisConnectionString: "localhost:6379",
    name: "Redis Check",
    failureStatus: HealthStatus.Degraded | HealthStatus.Unhealthy,
    tags: new[] { "redis" }
    );


var app = builder.Build();
app.UseHealthChecks("/health", new HealthCheckOptions()
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});
app.MapGet("/", () => "Hello World!");

app.Run();
