using System.Collections;
using System.Collections.Generic;
using Chasm.Rules;


public class gameManager
{
    public enum Turn
    {
        PLAYER_ONE,
        PLAYER_TWO
    }

    private Turn startingTurn;
    private Turn currentTurn;
    public gameManager()
    {
        startingTurn = (Turn)Random.Shared.Next(0, 2);
        currentTurn = startingTurn;
    }

    private List<Card> field = new();

    private void StartRound()
    {

    }
    public void CheckValidTrade()
    {
        
    }

    public void AcceptTrade()
    {
        
    }
    private void UpdateTurn()
    {
        
    }
    private bool IsRoundOver()
    {
        return false;
    }

    private bool IsGameOver()
    {
        return false;
    }

    private void EndRound()
    {
        
    }

    private void EndGame()
    {
        
    }

    private void CalculateScore()
    {
        
    }

}
