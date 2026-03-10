using Core.Models;

namespace Core.Rules;

public class DurakRules
{
    public bool CanBeat(Card attacker, Card defender, Suit trump)
    {
        return true;
    }

    public bool CanTrowIn(Card card, IReadOnlyList<TablePair> table)
    {
        return true;
    }

    public bool CanEndRound(GameState gameState)
    {
        return true;
    }

    public bool WhoAttackFirst(Player a, Player b, Suit trump)
    {
        return true;
    }
    
    public bool IsGameOver(GameState gameState)
    {
        return true;
    }
}