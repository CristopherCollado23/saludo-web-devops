var builder = WebApplication.CreateBuilder(args);

var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

var app = builder.Build();

app.MapGet("/", () => Results.Content(
    "<h1>Hola Mundo desde Docker con C# - DevOps ITLA (CI/CD)</h1>",
    "text/html; charset=utf-8"));

app.Run();