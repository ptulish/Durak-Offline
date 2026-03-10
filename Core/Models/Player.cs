namespace Core.Models;

public class Player
{
    public string Name { get; }
    public Hand Hand  { get; }

    public Player(string name)
    {
        Name = name;
        Hand = new Hand();
    }

    public Card TakeCard(Deck deck)
    {
        Card cardToTake = deck.Draw();
        Hand.AddCard(cardToTake);
        return cardToTake;
    }
    
    public bool RemoveCard(Card cardToRemove)
    {
        return Hand.RemoveCard(cardToRemove);
    }

    public string ShowCards()
    {
        return Hand.ToString();
    }
    
    public override string ToString()
    {
        return $"{Name}: {Hand}";
    }
}