using System;
using NUnit.Framework;
using CharacterApp;

namespace CharacterTests;

[TestFixture]
public class CharacterTests
{
    private CharacterManager _manager;
    private MockLogger _mockLogger;

    [SetUp]
    public void Setup()
    {
        // Ініціалізація нових екземплярів перед кожним тестом для ізоляції.
        _mockLogger = new MockLogger();
        _manager = new CharacterManager(_mockLogger);
    }

    [Test]
    [TestCase(1, -5)]
    [TestCase(10, -5)]
    [TestCase(11, 0)]
    [TestCase(50, 0)]
    [TestCase(51, 10)]
    [TestCase(90, 10)]
    [TestCase(91, 25)]
    [TestCase(100, 25)]
    public void CalculateStatModifier_ValidValues_ReturnsExpectedModifier(int statValue, int expectedModifier)
    {
        int actualModifier = _manager.CalculateStatModifier(statValue);
        Assert.That(actualModifier, Is.EqualTo(expectedModifier));
    }

    [Test]
    [TestCase(0)]
    [TestCase(101)]
    public void CalculateStatModifier_OutOfRangeValues_ThrowsArgumentOutOfRangeException(int statValue)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _manager.CalculateStatModifier(statValue));
    }

    // Тестові дані для перевірки обчислення рівня (totalXp, expectedLevel).
    private static object[] XpCases =
    {
        new object[] { 0L, 1 },
        new object[] { 500L, 1 },
        new object[] { 1000L, 2 },
        new object[] { 2500L, 3 },
        new object[] { 15000000L, 15001 }
    };

    [Test]
    [TestCaseSource(nameof(XpCases))]
    public void CalculateLevel_ValidXp_ReturnsExpectedLevel(long totalXp, int expectedLevel)
    {
        int actualLevel = _manager.CalculateLevel(totalXp);
        
        Assert.That(actualLevel, Is.EqualTo(expectedLevel));
        
        // Перевірка наявності запису в лозі про новий рівень.
        Assert.That(_mockLogger.Logs.Count, Is.EqualTo(1));
        Assert.That(_mockLogger.Logs[0], Does.Contain(expectedLevel.ToString()));
    }

    [Test]
    public void CalculateLevel_NegativeXp_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _manager.CalculateLevel(-10L));
    }

    [Test]
    [TestCase(15, 5, 10)]
    [TestCase(5, 10, 0)] // Характеристика не може стати менше 0.
    [TestCase(0, 5, 0)]
    public void ApplyPenalty_VariousStats_ReturnsExpectedNewStat(int currentStat, int penaltyValue, int expectedNewStat)
    {
        int actualNewStat = _manager.ApplyPenalty(currentStat, penaltyValue);
        
        Assert.That(actualNewStat, Is.EqualTo(expectedNewStat));
        
        // Перевірка наявності запису в лозі про фінальне значення стата.
        Assert.That(_mockLogger.Logs.Count, Is.EqualTo(1));
        Assert.That(_mockLogger.Logs[0], Does.Contain(expectedNewStat.ToString()));
    }
}
