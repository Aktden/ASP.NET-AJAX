using Microsoft.Extensions.Logging.Abstractions;
using RequestLoggingApi.Middleware;

namespace RequestLoggingApi.Logging;

public sealed class RequestFileLoggerProvider : ILoggerProvider
{
    private readonly RequestFileLogger logger;

    public RequestFileLoggerProvider(string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        logger = new RequestFileLogger(path);
    }

    public ILogger CreateLogger(string categoryName) =>
        categoryName == typeof(RequestLoggingMiddleware).FullName ? logger : NullLogger.Instance;

    public void Dispose() { }

    private sealed class RequestFileLogger(string path) : ILogger
    {
        private readonly object writeLock = new();

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => logLevel == LogLevel.Information;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            if (!IsEnabled(logLevel))
            {
                return;
            }

            var line = $"{DateTimeOffset.UtcNow:O} {formatter(state, exception)}";
            lock (writeLock)
            {
                File.AppendAllText(path, line + Environment.NewLine);
            }
        }
    }
}
