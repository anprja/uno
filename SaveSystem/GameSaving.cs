using System.Text.Json;
using Domain;

namespace SaveSystem;

public class GameSaving
{
    private const string DirectoryName = ""; // url to directory

    public static void Save(List<Player> players, List<Card> deck, List<Card> discardPile, Player currentPlayer,
        int currentPlayerIndex, bool isReverse, string gameName, Dictionary<string, string> rules)
    {
        var gameData = new GameState
        {
            Players = players,
            Deck = deck,
            DiscardPile = discardPile,
            CurrentPlayer = currentPlayer,
            CurrentPlayerIndex = currentPlayerIndex,
            IsReverse = isReverse,
            RulesDictionary = rules
        };
        string jsonGameState = JsonSerializer.Serialize(gameData);
        File.WriteAllText(Path.Combine(DirectoryName, gameName) + ".json", jsonGameState);
    }

    public static List<string> GetSavedGames()
    {
        string[] files = Directory.GetFiles(DirectoryName);

        return files.ToList();
    }

    public static GameState? LoadGame(string gameName)
    {
        string jsonGameState = File.ReadAllText(Path.Combine(DirectoryName, gameName));

        return JsonSerializer.Deserialize<GameState>(jsonGameState);
    }
}