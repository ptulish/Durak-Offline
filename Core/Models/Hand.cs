using System.Text;

namespace Core.Models;

public class Hand
{
    private readonly List<Card> _cards = new();
    public IReadOnlyList<Card> Cards => _cards;
    public Hand()
    {
        
    }

    public void AddCard(Card card)
    {
        _cards.Add(card);
    }

    public bool RemoveCard(Card card)
    {
        return _cards.Remove(card);
    }

    public override string ToString()
    {
        var sb = new StringBuilder();

        foreach (var card in _cards)
        {
            sb.AppendLine(card.ToString());
        }

        return sb.ToString().TrimEnd();
    }
}