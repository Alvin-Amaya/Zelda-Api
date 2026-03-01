using Zelda_Api.Enities;
using Zelda_Api.Services;

ProviderService<Game> gameService = new ProviderService<Game>("games");
List<Game> games = await gameService.GetElements();

Console.WriteLine("Zelda Games:");
foreach (var game in games)
{
    Console.WriteLine(game);
}