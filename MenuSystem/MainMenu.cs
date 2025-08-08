using DAL;
using Domain;
using SaveSystem;

namespace MenuSystem;

public class MainMenu(IGameRepository gameRepository)
{
    private IGameRepository GameRepo { get; } = gameRepository;

    private string? _userShortcutChoice;

    public const string Separator = "-----------------------------------------------";

    public void DrawMainMenu()
    {
        Console.Clear();
        Console.WriteLine("------------------ MAIN MENU ------------------" + "\n");
        Console.WriteLine("1) PLAY");
        Console.WriteLine("2) LOAD GAME");
        Console.WriteLine("3) EXIT");
        Console.WriteLine("\n");
        Console.Write("Your choice: ");
        _userShortcutChoice = Console.ReadLine();
        EnterShortcut();
        Console.WriteLine("\n");
        Console.WriteLine(Separator + "\n");
    }

    private void EnterShortcut()
    {
        Console.Clear();
        if (_userShortcutChoice == "1") // play
        {
            var menu = new MenuPlay(GameRepo, new GameState());
            menu.DrawPlayMenu();
        }

        else if (_userShortcutChoice == "2") // load
        {
            var menu = new MenuLoad(GameRepo, new GameSaving(), new GameState());
            menu.DrawLoadMenu();
        }

        else if (_userShortcutChoice == "3") // exit
        {
            Console.WriteLine(">>> Exiting...");
            Environment.Exit(0);
            // "0" is used to indicate that the program has terminated successfully without any errors
        }

        else
        {
            Console.WriteLine(">>> Undefined shortcut <<<" + "\n");
            var menu = new MainMenu(GameRepo);
            menu.DrawMainMenu();
        }
    }
}