using Zelda_Api.Enities;
using Zelda_Api.Services;

GameService gameService = new GameService();
List<Game> games = await gameService.GetGames();

Console.WriteLine("Zelda Games:");
foreach (var game in games)
{
    Console.WriteLine($"{game.name}");
}