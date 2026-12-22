using System.Collections.Generic;
using UnityEngine;


public class Hand
{
    private List<Card> _hand = new List<Card>();
    private bool _handIsEmpty = false; 

    [SerializeField] private int _handSize;

    public int Count { get { return _hand.Count; } } 
    public int HandSize { get { return _handSize; } }

    public void SetHandEmpty (bool value) { _handIsEmpty = value; }
    public List<Card> getHand() { return _hand; }
}
/*namespace Chasm.Hand
{
    
}*/
