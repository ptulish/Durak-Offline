using Core.Models;

Deck deck = new Deck();

Console.WriteLine("Новая колода:");
Console.WriteLine(deck);

deck.Shuffle();

Console.WriteLine();
Console.WriteLine("После перемешивания:");
Console.WriteLine(deck);

Card card = deck.Draw();
Console.WriteLine();
Console.WriteLine("Взяли карту:");
Console.WriteLine(card);