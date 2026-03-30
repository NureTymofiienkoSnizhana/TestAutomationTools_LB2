using System;

namespace CharacterApp;

public class ConsoleLogger : ILogger
{
    // Реалізація логування у консоль.
    public void Log(string message)
    {
        Console.WriteLine($"[LOG]: {message}");
    }
}
