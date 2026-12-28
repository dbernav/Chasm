using System;
using System.Collections.Generic;
using System.Linq;
using Chasm;
using Chasm.Rules;

Deck deck = new Deck();

Console.WriteLine("--- Deck Initialization ---");
Console.WriteLine($"Card Count: {deck.DeckCount()}");

deck.InitializeDeck();

Console.WriteLine("\n--- Deck Reinitialization ---");
Console.WriteLine($"Card Count: {deck.DeckCount()}");

List<Card> unshuffled = new();

while (!deck.IsEmpty())
{
    unshuffled.Add(deck.DrawCard()!);
}

deck.InitializeDeck();
deck.Shuffle();

Console.WriteLine("\n--- Shuffle Test ---");

List<Card> shuffled = new();

while (!deck.IsEmpty())
{
    Card card = deck.DrawCard()!;
    shuffled.Add(card);

    Console.WriteLine($"{card.rank} of {card.suit}");
}

var originalOrder = unshuffled.Select(c => (c.rank, c.suit));
var shuffledOrder = shuffled.Select(c => (c.rank, c.suit));

Console.WriteLine("\n--- Validation ---");

Console.WriteLine($"Total Cards: {shuffled.Count}");
Console.WriteLine($"Unique Cards: {shuffledOrder.Distinct().Count()}");
Console.WriteLine($"Order Changed: {!originalOrder.SequenceEqual(shuffledOrder)}");
Console.WriteLine($"Contents Preserved: {originalOrder.ToHashSet().SetEquals(shuffledOrder)}");
Console.WriteLine($"Deck Empty: {deck.IsEmpty()}");
Console.WriteLine($"Empty Draw Returns Null: {deck.DrawCard() == null}");