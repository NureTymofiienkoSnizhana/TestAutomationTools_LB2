using System.Collections.Generic;
using CharacterApp;

namespace CharacterTests;

public class MockLogger : ILogger
{
    public List<string> Logs { get; } = new List<string>();

    // Збереження повідомлення логу в список для подальшої перевірки.
    public void Log(string message)
    {
        Logs.Add(message);
    }
}
