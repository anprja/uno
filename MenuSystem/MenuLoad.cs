using DAL;
using Domain;
using SaveSystem;

namespace MenuSystem;

public class MenuLoad(IGameRepository gameRepository, GameSaving gameSaving, GameState gameState)
{
    private IGameRepository GameRepo { get; set; } = gameRepository;
    private GameState GameState { get; set; } = gameState;
    private string? _dbChoice;
    private string? _jsonChoice;
    private string? _loadingChoice;
    private readonly Dictionary<int, string> _gameName = new();

    public void DrawLoadMenu()
    {
        Console.WriteLine("------------------ LOAD MENU ------------------" + "\n");
        Console.WriteLine(">>> Choose where you want to load your game from <<<" + "\n");
        Console.WriteLine("j) json");
        Console.WriteLine("d) database" + "\n");

        Console.Write("Your choice: ");
        _loadingChoice = Console.ReadLine();

        if (_loadingChoice == "d")
        {
            Console.WriteLine(">>> Choose the game you want to load <<<" + "\n");
            var saveGameList = GameRepo.GetSaveGames();
            var saveGameListDisplay = saveGameList.Select((s, i) => (i + 1) + " - " + s).ToList();

            if (saveGameListDisplay.Count != 0)
            {
                Console.WriteLine(string.Join("\n", saveGameListDisplay));
            }

            Console.WriteLine("\n");
            Console.WriteLine("b) BACK" + "\n");
            Console.Write("Your choice: ");
            _dbChoice = Console.ReadLine();
            Console.Clear();
            EnterShortcutDatabase();
        }
        else if (_loadingChoice == "j")
        {
            var games = GameSaving.GetSavedGames();
            for (int i = 0; i < games.Count; i++)
            {
                Console.WriteLine($"{i + 1}) {games[i]}");
                _gameName.Add(i + 1, Path.GetFileName(games[i]));
            }

            Console.WriteLine("b) BACK" + "\n");
            Console.Write("Your choice: ");
            _jsonChoice = Console.ReadLine();
            Console.Clear();
            Console.WriteLine(">>> Undefined shortcut <<<");
            EnterShortcutJson();
        }
        else
        {
            Console.Clear();
            Console.WriteLine(">>> Undefined shortcut <<<");
            DrawLoadMenu();
        }
    }

    private void EnterShortcutDatabase()
    {
        var saveGameList = GameRepo.GetSaveGames();
        var saveGameListDisplay = saveGameList.Select((s, i) => (i + 1) + " - " + s).ToList();

        if (saveGameListDisplay.Count == 0) return;

        if (int.TryParse(_dbChoice, out var userChoice))
        {
            if (userChoice < 1 || userChoice > saveGameListDisplay.Count)
            {
                Console.WriteLine(">>> Undefined shortcut <<<");
                _dbChoice = Console.ReadLine() ?? "";
                EnterShortcutDatabase();
            }

            var gameId = saveGameList[userChoice - 1].id;
            Console.WriteLine($"Loading file: {gameId}");
            var newGameState = GameRepo.LoadGame(gameId);
            Console.Clear();
            var menuPlay = new MenuPlay(GameRepo, newGameState);
            menuPlay.DrawPlayMenu(true);
        }
        else if (_dbChoice == "b")
        {
            var menu = new MainMenu(GameRepo);
            Console.Clear();
            menu.DrawMainMenu();
        }
        else
        {
            Console.WriteLine("Undefined shortcut");
            _dbChoice = Console.ReadLine() ?? "";
            EnterShortcutDatabase();
        }
    }

    private void EnterShortcutJson()
    {
        if (int.TryParse(_jsonChoice, out int choice))
        {
            if (_gameName.TryGetValue(choice, out var value))
            {
                var loadGame = GameSaving.LoadGame(value);
                if (loadGame != null)
                {
                    GameState.Players = loadGame.Players;
                    GameState.CurrentPlayerIndex = loadGame.CurrentPlayerIndex;
                    GameState.Deck = loadGame.Deck;
                    GameState.CurrentPlayer = loadGame.CurrentPlayer;
                    GameState.IsReverse = loadGame.IsReverse;
                    GameState.DiscardPile = loadGame.DiscardPile;
                    GameState.RulesDictionary = loadGame.RulesDictionary;
                    var menuPlay = new MenuPlay(GameRepo, GameState);
                    menuPlay.DrawPlayMenu(true);
                }
            }
        }
        else if (_jsonChoice == "b")
        {
            var menu = new MainMenu(GameRepo);
            Console.Clear();
            menu.DrawMainMenu();
        }
        else
        {
            Console.WriteLine("Undefined shortcut");
            _jsonChoice = Console.ReadLine() ?? "";
            EnterShortcutJson();
        }
    }
}