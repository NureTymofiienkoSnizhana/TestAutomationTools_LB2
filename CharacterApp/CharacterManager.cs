using System;

namespace CharacterApp;

public class CharacterManager
{
    private readonly ILogger _logger;

    // Ініціалізація менеджера з підтримкою Dependency Injection.
    public CharacterManager(ILogger logger)
    {
        _logger = logger;
    }

    // Розрахунок модифікатора характеристики.
    public int CalculateStatModifier(int value)
    {
        if (value < 1 || value > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(value), "Stat value must be between 1 and 100.");
        }

        if (value <= 10) return -5;
        if (value <= 50) return 0;
        if (value <= 90) return 10;
        
        return 25; // 91-100
    }

    // Розрахунок рівня на основі великої кількості досвіду.
    public int CalculateLevel(long totalXp)
    {
        if (totalXp < 0) 
        {
            throw new ArgumentOutOfRangeException(nameof(totalXp), "Досвід не може бути від'ємним.");
        }

        int level = 1 + (int)(totalXp / 1000);
        _logger.Log($"Розраховано рівень: {level} (Загальний досвід: {totalXp})");
        return level;
    }

    // Обробка штрафів характеристик (характеристика не може впасти нижче 0).
    public int ApplyPenalty(int currentStat, int penaltyValue)
    {
        int newStat = Math.Max(0, currentStat - penaltyValue);
        _logger.Log($"Застосовано штраф {penaltyValue} до характеристики {currentStat}. Нове значення: {newStat}");
        return newStat;
    }
}
