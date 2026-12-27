using System;
using System.Collections.Generic;
using Chasm.Rules;

Card played = new Card(SuitEnum.Hearts, 7);

void TestCapture(string testName, Card[] field)
{
    Console.WriteLine($"\n--- {testName} ---");

    CaptureInfo info = rulesEngine.EvaluateCapture(played, field);

    Console.WriteLine($"Capture rule: {info.captureRule}");
    Console.WriteLine($"Candidates: {info.captureCandidates.Count}");

    foreach (var pair in info.captureCandidates)
    {
        Console.WriteLine(
            $"{pair.Key.rank} of {pair.Key.suit} | {pair.Value}");
    }
}

// Test 1: Equal capture
TestCapture("Equal Capture", new Card[]
{
    new Card(SuitEnum.Clubs, 7),
    new Card(SuitEnum.Diamonds, 7),
    new Card(SuitEnum.Spades, 10)
});

// Test 2: Adjacent capture
TestCapture("Adjacent Capture", new Card[]
{
    new Card(SuitEnum.Clubs, 6),
    new Card(SuitEnum.Diamonds, 8),
    new Card(SuitEnum.Spades, 10)
});

// Test 3: Equal takes priority
TestCapture("Capture Priority", new Card[]
{
    new Card(SuitEnum.Clubs, 6),
    new Card(SuitEnum.Diamonds, 7),
    new Card(SuitEnum.Spades, 8)
});

// Test 4: No capture
TestCapture("No Capture", new Card[]
{
    new Card(SuitEnum.Clubs, 2),
    new Card(SuitEnum.Diamonds, 4),
    new Card(SuitEnum.Spades, 10)
});

// Test 5: Empty field
TestCapture("Empty Field", Array.Empty<Card>());

// Test 6: Adjacent selection processing
Console.WriteLine("\n--- Adjacent Selection ---");

Card six = new Card(SuitEnum.Clubs, 6);
Card otherSix = new Card(SuitEnum.Diamonds, 6);
Card eight = new Card(SuitEnum.Spades, 8);

CaptureInfo adjacentInfo = rulesEngine.EvaluateCapture(
    played, new Card[] { six, otherSix, eight });

List<Card> selectedCards = new List<Card>();

bool success = rulesEngine.ProcessSelection(
    six, adjacentInfo, selectedCards);

Console.WriteLine($"Success: {success}");
Console.WriteLine($"Selected: {selectedCards.Count}");
Console.WriteLine(
    $"Remaining: {adjacentInfo.captureCandidates.Count}");

// Attempt to select another six
success = rulesEngine.ProcessSelection(
    otherSix, adjacentInfo, selectedCards);

Console.WriteLine($"Second six accepted: {success}");

// Select the eight
success = rulesEngine.ProcessSelection(
    eight, adjacentInfo, selectedCards);

Console.WriteLine($"Eight accepted: {success}");
Console.WriteLine($"Total selected: {selectedCards.Count}");
Console.WriteLine(
    $"Remaining: {adjacentInfo.captureCandidates.Count}");

// Test 7: Equal selection processing
Console.WriteLine("\n--- Equal Selection ---");

Card equalCard = new Card(SuitEnum.Clubs, 7);

CaptureInfo equalInfo = rulesEngine.EvaluateCapture(
    played, new Card[]
    {
        equalCard,
        new Card(SuitEnum.Diamonds, 7)
    });

selectedCards.Clear();

success = rulesEngine.ProcessSelection(
    equalCard, equalInfo, selectedCards);

Console.WriteLine($"Success: {success}");
Console.WriteLine($"Selected: {selectedCards.Count}");
Console.WriteLine(
    $"Remaining: {equalInfo.captureCandidates.Count}");

// Test 8: Toroidal adjacency
Console.WriteLine("\n--- Toroidal Adjacency ---");

played = new Card(SuitEnum.Hearts, 1);

TestCapture("Ace Wraparound", new Card[]
{
    new Card(SuitEnum.Clubs, 13),
    new Card(SuitEnum.Diamonds, 2),
    new Card(SuitEnum.Spades, 12)
});