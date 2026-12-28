using System;
using System.Collections.Generic;
using Chasm.Rules;

public class Deck
{
    private const int DECK_SIZE = 52;
    private List<Card> mDeck = new List<Card>();

    public Deck()
    {
        InitializeDeck();
        Shuffle();
    }

    public int DeckCount()
    {
        return mDeck.Count;
    }

    public bool IsEmpty()
    {
        return mDeck.Count == 0;
    }

    public void InitializeDeck()
    {
        mDeck.Clear();

        // TODO: Generate 52 unique cards.
        for (int i = 1; i < 5; ++i)
        {
            for (int j = 1; j < 14; ++j)
            {
                mDeck.Add(new Card((SuitEnum)i, j));
            }
        }
    }

    public void Shuffle()
    {
        int rand_index;
        Card temp;

        for (int lastIndex = mDeck.Count - 1; lastIndex > 0; --lastIndex)
        {
            rand_index = Random.Shared.Next(0, lastIndex + 1);

            temp = mDeck[lastIndex];
            mDeck[lastIndex] = mDeck[rand_index];
            mDeck[rand_index] = temp;
        }
    }

    public Card? TakeCard()
    {
        if (IsEmpty())
        {
            return null;
        }

        int lastIndex = mDeck.Count - 1;

        Card card = mDeck[lastIndex];
        mDeck.RemoveAt(lastIndex);

        return card;
    }
}