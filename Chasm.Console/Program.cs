using Chasm.Rules;

Card played = new Card(SuitEnum.Hearts, 7);

Card sixClubs = new Card(SuitEnum.Clubs, 6);
Card sixDiamonds = new Card(SuitEnum.Diamonds, 6);
Card eightHearts = new Card(SuitEnum.Hearts, 8);
Card eightClubs = new Card(SuitEnum.Clubs, 8);

Card[] middle = new Card[]
{
    sixClubs,
    sixDiamonds,
    eightHearts,
    eightClubs
};

// STEP 1: Test relationship detection
Console.WriteLine("=== RELATIONSHIP DETECTION ===");
Console.WriteLine($"Played rank: {played.rank}");

foreach (Card card in middle)
{
    Console.WriteLine(
        $"{card.rank} of {card.suit}: " +
        $"IsAdjacent = {rulesEngine.IsAdjacent(played.rank, card.rank)}, " +
        $"Relationship = {rulesEngine.CheckRanks(played.rank, card.rank)}");
}

// STEP 2: Gather relationships
Dictionary<Card, RankRelationship> pairs =
    rulesEngine.GatherRelationships(played.rank, middle);

Console.WriteLine("\n=== BEFORE FILTERING ===");
Console.WriteLine($"Candidates: {pairs.Count}");

foreach (Card card in pairs.Keys)
{
    Console.WriteLine(
        $"{card.rank} of {card.suit}: {pairs[card]}");
}

// STEP 3: Filter by priority
pairs = rulesEngine.FilterByPriority(pairs);

Console.WriteLine("\n=== AFTER FILTERING ===");
Console.WriteLine($"Candidates: {pairs.Count}");

foreach (Card card in pairs.Keys)
{
    Console.WriteLine(
        $"{card.rank} of {card.suit}: {pairs[card]}");
}

// STEP 4: Test selection
Console.WriteLine("\n=== SELECTION TESTS ===");

List<Card> selectedCards = new List<Card>();

int passed = 0;

RunTest(sixDiamonds, true, 2, 1);
RunTest(sixClubs, false, 2, 1);
RunTest(eightClubs, true, 0, 2);
RunTest(eightHearts, false, 0, 2);

Console.WriteLine($"\nTests passed: {passed}/4");

void RunTest(Card selection, bool expected,
    int expectedRemaining, int expectedSelected)
{
    bool result = rulesEngine.ProcessSelection(
        selection, pairs, selectedCards);

    bool success =
        result == expected &&
        pairs.Count == expectedRemaining &&
        selectedCards.Count == expectedSelected;

    if (success)
        passed++;

    Console.WriteLine("----------------------------");
    Console.WriteLine($"Selecting: {selection.rank} of {selection.suit}");
    Console.WriteLine($"Accepted: {result}");
    Console.WriteLine($"Expected: {expected}");
    Console.WriteLine($"Remaining candidates: {pairs.Count}");

    foreach (Card card in pairs.Keys)
        Console.WriteLine($"  {card.rank} of {card.suit}");

    Console.WriteLine($"Selected cards: {selectedCards.Count}");

    foreach (Card card in selectedCards)
        Console.WriteLine($"  {card.rank} of {card.suit}");

    Console.WriteLine(success ? "PASS" : "FAIL");
}