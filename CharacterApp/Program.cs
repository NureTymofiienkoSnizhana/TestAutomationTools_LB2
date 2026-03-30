using System;
using CharacterApp;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=================================================");
Console.WriteLine("       Welcome to Character Stats Manager!       ");
Console.WriteLine("=================================================");
Console.WriteLine("Правила розрахунку модифікатора характеристик:");
Console.WriteLine(" * Від  1 до  10 : Штраф (-5)");
Console.WriteLine(" * Від 11 до  50 : Звичайний рівень (0)");
Console.WriteLine(" * Від 51 до  90 : Бонус (+10)");
Console.WriteLine(" * Від 91 до 100 : Максимальний бонус (+25)");
Console.WriteLine("-------------------------------------------------\n");

// Ініціалізація залежностей (Dependency Injection)
ILogger logger = new ConsoleLogger();
var manager = new CharacterManager(logger);

int[] testValues = { 5, 25, 75, 95, 105 };

Console.WriteLine("Розрахунок модифікаторів для заданого масиву значень:\n");

foreach (var val in testValues)
{
    try
    {
        int modifier = manager.CalculateStatModifier(val);
        string modifierStr = modifier > 0 ? $"+{modifier}" : modifier.ToString();
        Console.WriteLine($"Значення характеристики: {val,3} | Отриманий модифікатор: {modifierStr}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Значення характеристики: {val,3} | [ПОМИЛКА]: {ex.Message}");
    }
}

Console.WriteLine("\n-------------------------------------------------");
Console.WriteLine("Демонстрація розрахунку рівня (XP -> Level):");
long[] xpValues = { 0, 500, 1000, 9500, 15000000L };
foreach (var xp in xpValues)
{
    manager.CalculateLevel(xp);
}

Console.WriteLine("\n-------------------------------------------------");
Console.WriteLine("Демонстрація застосування штрафів (Stat - Penalty):");
manager.ApplyPenalty(15, 5);
manager.ApplyPenalty(8, 10); // Повинно зупинитись на 0

Console.WriteLine("\n=================================================");
Console.WriteLine("Демонстрацію успішно завершено.");
