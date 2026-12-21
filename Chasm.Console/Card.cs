using System.Collections;
using System.Collections.Generic;

public enum SuitEnum
{
    Hearts = 1,
    Clubs = 2,
    Diamonds = 3,
    Spades = 4
}
public class Card
{
    private readonly SuitEnum Suit;
    private readonly int Rank;

    public Card(SuitEnum _suit, int _rank)
    {
        if(!Enum.IsDefined(_suit))
        {
            throw new ArgumentOutOfRangeException("Suit not contained within enum list.");
        }
        else if(_rank < 1 || _rank > 13)
        {
            throw new ArgumentOutOfRangeException("Card has invalid rank.");
        }
        else{
            Suit = _suit;
            Rank = _rank;
        }
    }
    public SuitEnum suit { get { return Suit; }}
    public int rank { get { return Rank; } }
   
}
