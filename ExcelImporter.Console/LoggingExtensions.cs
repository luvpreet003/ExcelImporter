using Serilog;

public static class LoggingExtensions
{
    public static void ConfigureLogging()
    {
        Log.Logger =
            new LoggerConfiguration()
            .WriteTo.Console()
            .WriteTo.File(
                "Logs/log-.txt",
                rollingInterval:
                RollingInterval.Day)
            .CreateLogger();
    }
}