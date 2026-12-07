using RequestLoggingApi.Logging;
using RequestLoggingApi.Middleware;

var builder = WebApplication.CreateBuilder(args);

var logPath = Path.Combine(builder.Environment.ContentRootPath, "logs", "requests.log");
builder.Services.AddSingleton<ILoggerProvider>(_ => new RequestFileLoggerProvider(logPath));

var app = builder.Build();

// Внешний middleware видит статус ответа после обработки исключения.
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<GlobalExceptionMiddleware>();

app.MapGet("/api/ok", () => Results.Ok(new { message = "OK" }));
app.MapGet("/api/boom", ThrowTestException);

app.Run();

static IResult ThrowTestException() => throw new InvalidOperationException("Тестовое исключение.");
