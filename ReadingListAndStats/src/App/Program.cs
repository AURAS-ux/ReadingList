using ReadingList.src.App;
using ReadingList.src.Domain.Interfaces;
using ReadingList.src.Infrastructure;
using ReadingList.src.Infrastructure.Services;

try
{
    AppLogger.Initialize();

    AppLogger.Logger.Information("Starting ReadingList App...");

    IConsoleGui app = new ConsoleGui();
    await app.RunAsync();

    AppLogger.Logger.Information("Application shutting down.");
}
catch (Exception ex)
{
    AppLogger.Logger?.Fatal(ex, "Fatal error");
}
finally
{
    AppLogger.Close();
}
