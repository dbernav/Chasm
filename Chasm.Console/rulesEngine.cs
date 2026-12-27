using System.Collections;
using System.Collections.Generic;
using System.Linq;

public enum RankRelationship {NONE = 0, EQUAL = 1, ADJACENT = 2}

public readonly struct CaptureInfo
{
        public readonly RankRelationship captureRule;
        public readonly Dictionary<Card, RankRelationship> captureCandidates;

    public CaptureInfo(RankRelationship rule, Dictionary<Card, RankRelationship> candidates)
    {
        captureRule = rule;
        captureCandidates = candidates;    
    }
}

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

        // gathers all cards that have a relationship
        public static Dictionary<Card, RankRelationship> GatherRelationships(
            int played, Card[] field)
        {
            Dictionary<Card, RankRelationship> pairs = new Dictionary<Card, RankRelationship>();
            foreach (Card card in field)
            {
                RankRelationship relationship = rulesEngine.CheckRanks(played, card.rank); 
                if (relationship != RankRelationship.NONE)
                {
                    pairs.Add(card, relationship);
                }
            }
            return pairs;
        }

        //filters all cards by relationship, returns if all NONE, ADJACENT, or empty
        public static Dictionary<Card, RankRelationship> FilterByPriority(
        Dictionary<Card, RankRelationship> pairs)
        {
            if (!pairs.ContainsValue(RankRelationship.EQUAL))
            {
                return pairs;
            }

            Dictionary<Card, RankRelationship> equalPairs =
                new Dictionary<Card, RankRelationship>();

            foreach (Card card in pairs.Keys)
            {
                if (pairs[card] == RankRelationship.EQUAL)
                {
                    equalPairs.Add(card, pairs[card]);
                }
            }

            return equalPairs;
        }

        //processes adjacent cards in selection
        public static bool ProcessAdjacentSelection(
            Card selection, Dictionary<Card, RankRelationship> pairs,
            List<Card> selectedCards)
        {
            List<Card> cardsToRemove = new List<Card>();
            if (pairs.Count > 0 && pairs.ContainsKey(selection))
            {
                selectedCards.Add(selection);
                foreach (Card card in pairs.Keys)
                {
                    if (card.rank == selection.rank)
                    {
                        cardsToRemove.Add(card);
                    }
                }

                foreach (Card card in cardsToRemove)
                {
                    pairs.Remove(card);
                } 
                return true;  
            }

            else { return false; }
        }

        //processes equal cards in selection
        public static void ProcessEqualSelection(
            Card selection, Dictionary<Card, RankRelationship> pairs,
            List<Card> selectedCards
        )
        {
           selectedCards.AddRange(pairs.Keys);
           pairs.Clear();
        }

        public static CaptureInfo EvaluateCapture(Card played, Card[] field)
        {
            Dictionary<Card, RankRelationship> pairs = GatherRelationships(played.rank, field);
            pairs = FilterByPriority(pairs);

            CaptureInfo candidates = new CaptureInfo(pairs.Values.FirstOrDefault(), pairs);
            return candidates;
        }

       public static bool ProcessSelection(
            Card selection,
            CaptureInfo captureInfo,
            List<Card> selectedCards)
            {
                Dictionary<Card, RankRelationship> pairs = captureInfo.captureCandidates;

                switch (captureInfo.captureRule)
                {
                    case RankRelationship.EQUAL:
                        if (pairs.Count == 0)
                            return false;

                        ProcessEqualSelection(selection, pairs, selectedCards);
                        return true;

                    case RankRelationship.ADJACENT:
                        return ProcessAdjacentSelection(
                            selection, pairs, selectedCards);

                    default:
                        return false;
                }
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

