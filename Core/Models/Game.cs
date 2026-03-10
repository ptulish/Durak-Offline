namespace Core.Models;

public class Game
{
    public Deck Deck { get;  private set; }
    public List<Player> Players { get; }
    public bool IsGameOver { get;  private set; }

    public Game()
    {
        Players = new List<Player>();
    }

    public void StartGame()
    {
        Deck = new Deck();
        Players.Clear();
        
        Console.WriteLine($"Game started at {DateTime.Now}");
        ReadPlayerName("Player1");
        ReadPlayerName("Player2");
        Deck.Shuffle();
        
        foreach (var player in Players)
        {
            for (int i = 0; i < 6; i++)
            {
                player.TakeCard(Deck);
            }
        }
        IsGameOver = false;
    }

    private void ReadPlayerName(string player)
    {
        Console.WriteLine($"{player}, please enter your name: ");
        var name = Console.ReadLine();

        while (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Please enter your name: ");
            name = Console.ReadLine();
        }
        Players.Add(new Player(name));
    }

}