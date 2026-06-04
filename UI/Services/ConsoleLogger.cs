using System;

namespace UI.Services;

public static class ConsoleLogger
{
    public static void LogStatus(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"[СИСТЕМА]: {message}");
        Console.ResetColor();
    }

    public static void LogAlert(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"[УВАГА]: {message}");
        Console.ResetColor();
    }

    public static void LogInfo(string message)
    {
        Console.WriteLine(message);
    }
}