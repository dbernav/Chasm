using System.Collections.Generic;
using Chasm.Rules;

namespace Chasm;
public class Player
{
    private List<Card> hand = new();
    private List<Card> capturedCards = new();

    public Player()
    {
    }

    public void InitializeHand(Deck deck)
    {
        for(int i = 0; i < 6; ++i)
        {
           Card? card = deck.DrawCard();
           if (card != null)
            {
                hand.Add(card);
            }
        }
    }
    public void PlayCard()
    {
        //abcdefg
        
    }
}

 