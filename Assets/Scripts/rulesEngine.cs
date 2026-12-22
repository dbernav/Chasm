using System.Collections;
using System.Collections.Generic;
using System.Linq;

public enum RankRelationship {NONE = 0, EQUAL = 1, ADJACENT = 2}
namespace Chasm.Rules
{
    public static class rulesEngine
    {
        public static bool IsMatch(int rank1, int rank2)
        {
            if (rank1 == rank2) { return true; } 
            else {return false;}
        }

        public static bool IsAdjacent(int rank1, int rank2)
        {
            int r1 = rank1 - 1;
            int r2 = rank2 - 1;

            int lowerNeighbor = (r1 + 12) % 13;
            int higherNeighbor = (r1 + 1) % 13;

            if (lowerNeighbor == r2 || higherNeighbor == r2) { return true; }
            else { return false; }
        }

        public static int score(KeyValuePair<int, int> cards)
        {
           // return cards.Values.Max() - cards.Values.Min();
           return 0;
        }

        public static RankRelationship CheckRanks(int rank1, int rank2)
        {
            if (IsMatch(rank1, rank2)) { return RankRelationship.EQUAL; }
            else if (IsAdjacent(rank1, rank2)) { return RankRelationship.ADJACENT; }
            else { return RankRelationship.NONE; }
        }

        // return true if player wins round
        public static bool CompareScore(int[] playerScores, int[] opponentScores)
        {
            int playerSum = 0, opponentSum = 0;
            for (int i = 0; i < playerScores.Length; ++i) // be careful about this length - the two NEED to match for this to work
            {
                playerSum += playerScores[i];
                opponentSum += opponentScores[i];
            }

            if ( playerSum > opponentSum ) { return true; }
            else { return false; }
        }
    }
}

