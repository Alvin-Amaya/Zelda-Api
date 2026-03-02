// Alvin Amaya | 20241930068

using Zelda_Api.Enities;
using Zelda_Api.Services;

Console.WriteLine("Fetching data from Zelda API...");

ProviderService<Game> gameService = new ProviderService<Game>("games");
List<Game> games = await gameService.GetElements();

ProviderService<Characters> characterService = new ProviderService<Characters>("characters");
List<Characters> characters = await characterService.GetElements();

ProviderService<Bosses> bossService = new ProviderService<Bosses>("bosses");
List<Bosses> bosses = await bossService.GetElements();

ProviderService<Dungeons> dungeonService = new ProviderService<Dungeons>("dungeons");
List<Dungeons> dungeons = await dungeonService.GetElements();

ProviderService<Items> itemService = new ProviderService<Items>("items");
List<Items> items = await itemService.GetElements();

ProviderService<Monsters> monsterService = new ProviderService<Monsters>("monsters");
List<Monsters> monsters = await monsterService.GetElements();

ProviderService<Places> placeService = new ProviderService<Places>("places");
List<Places> places = await placeService.GetElements();

void printElements<T>(List<T> elements, string message)
{
    Console.WriteLine(message);
    foreach (var element in elements)
    {
        Console.WriteLine(element);
    }
}

while (true)
{
    Console.WriteLine("\n== Menu ==" +
        "\n1. Games" +
        "\n2. Characters" +
        "\n3. Bosses" +
        "\n4. Dungeons" +
        "\n5. Places" +
        "\n6. Monsters" +
        "\n7. Items" +
        "\n0. Exit");
    Console.Write("Select an option: ");
    int input = Convert.ToInt32(Console.ReadLine());

    switch (input)
    {
        case 1:
            printElements(games, "Games: ");
            break;
        case 2:
            printElements(characters, "Characters: ");
            break;
        case 3:
            printElements(bosses, "Bosses: ");
            break;
        case 4:
            printElements(dungeons, "Dungeons: ");
            break;
        case 5:
            printElements(places, "Places: ");
            break;
        case 6:
            printElements(monsters, "Monsters: ");
            break;
        case 7:
            printElements(items, "Items: ");
            break;
        case 0:
            Console.WriteLine("Exiting...");
            return;
        default:
            Console.WriteLine("Invalid input.");
            break;
    }
}