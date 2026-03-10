using System;
using System.Collections.Generic;
using Core.Models;

namespace Core.Models;

public class Deck
{
    private readonly List<Card> _cards = new();

    public IReadOnlyList<Card> Cards => _cards;
    
    public int Count => _cards.Count;

    public Deck()
    {
        foreach (Suit suit in Enum.GetValues(typeof(Suit)))
        {
            foreach (Rank rank in Enum.GetValues(typeof(Rank)))
            {
                _cards.Add(new Card(suit, rank));
            }
        }
    }

    public void Shuffle()
    {
        for (int i = _cards.Count - 1; i > 0; i--)
        {
            int j = Random.Shared.Next(i + 1);

            (_cards[i], _cards[j]) = (_cards[j], _cards[i]);
        }
    }

    public Card Draw()
    {
        if (_cards.Count == 0)
            throw new InvalidOperationException("The deck is empty.");

        Card topCard = _cards[0];
        _cards.RemoveAt(0);
        return topCard;
    }
    
    public List<Card> DrawMultiple(int amount)
    {
        if (_cards.Count == 0)
            throw new InvalidOperationException("The deck is empty.");
        
        List<Card> cardsToTake = new List<Card>();
        
        for (int i = 0; i < amount; i++)
        {
            cardsToTake.Add(_cards[0]);
            _cards.RemoveAt(0);
        }
        
        return cardsToTake;
    }


    public override string ToString()
    {
        return string.Join(Environment.NewLine, _cards);
    }
}