using System;
using System.IO;
using System.Text.Json;

namespace TourAgency.WinForms;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        var connectionString = ResolveConnectionString();
        Application.Run(new MainForm(connectionString));
    }

    private static string ResolveConnectionString()
    {
        var appSettingsPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (!File.Exists(appSettingsPath))
        {
            appSettingsPath = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "appsettings.json");
        }

        if (!File.Exists(appSettingsPath))
        {
            throw new InvalidOperationException("Файл appsettings.json не найден.");
        }

        var json = File.ReadAllText(appSettingsPath);
        using var doc = JsonDocument.Parse(json);

        if (doc.RootElement.TryGetProperty("ConnectionStrings", out var connectionStrings) &&
            connectionStrings.TryGetProperty("TourAgencyDb", out var connValue))
        {
            var value = connValue.GetString();
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }
        }

        throw new InvalidOperationException("Строка подключения ConnectionStrings:TourAgencyDb не задана.");
    }
}
