var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHealthChecksUI(settings =>
{
    settings.AddHealthCheckEndpoint("Service A", "https://localhost:7077/health");
    settings.AddHealthCheckEndpoint("Service B", "https://localhost:7094/health");

}).AddSqlServerStorage("Server=localhost,56094;Database=HealthChecksDb;User Id=sa;Password=A12b13c14.;TrustServerCertificate=True;");

var app = builder.Build();

app.UseHealthChecksUI(options =>
{
    options.UIPath = "/health-ui";
});

app.MapGet("/", () => "Hello World!");

app.Run();
