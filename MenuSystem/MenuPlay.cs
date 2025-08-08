using System.Text.Json;
using DAL;
using Domain;
using Player = Domain.Player;

namespace MenuSystem;

public class MenuPlay
{
    private IGameRepository GameRepo { get; }
    private GameState State { get; }
    private string? _userShortcutChoice;
    private string? CountOfRealPlayers { get; set; }
    private string? CountOfAiPlayers { get; set; }
    private readonly Game _game;
    private Dictionary<string, string> _dictionary = default!;

    public MenuPlay(IGameRepository gameRepository, GameState state)
    {
        GameRepo = gameRepository;
        State = state;
        _game = new Game(State, GameRepo);
    }

    public void DrawPlayMenu(bool load = false)
    {
        if (!load)
        {
            Console.WriteLine("------------------ SETTINGS -------------------" + "\n");
            AskRules();

            Console.Clear();
            _game.NewGame();
        }

        while (!PlayerWonTheGame())
        {
            while (!DrawRoundEndMenu())
            {
                _game.UserChoice();
                DrawNextPlayerMenu();
                Console.Clear();
            }

            Console.Clear();
            _game.NewGame();
        }
    }

    private static bool TryParseInt(string input, out int result)
    {
        return int.TryParse(input, out result);
    }

    private static bool ValidateNumericInput(string input, out int result, int minValue = int.MinValue,
        int maxValue = int.MaxValue)
    {
        if (TryParseInt(input, out result) && result >= minValue && result <= maxValue)
        {
            return true;
        }

        Console.WriteLine($">>> Invalid input. Please enter a valid number between {minValue} and {maxValue} <<<");
        return false;
    }

    private void AskRules()
    {
        while (true)
        {
            Console.Write("Choose type of rules: official/custom (o/c) ");
            var typeOfRules = Console.ReadLine();
            var text = File.ReadAllText(@"C:\Users\shani\RiderProjects\icd0008-23f\Uno\RulesSystem\Rules.json");
            _dictionary = JsonSerializer.Deserialize<Dictionary<string, string>>(text)!;

            if (typeOfRules == "o")
            {
                Console.WriteLine(">>> Playing by official rules <<<" + "\n");
                Console.WriteLine(">>> You can have a maximum of 10 players <<<");
                State.RulesDictionary = _dictionary;
                AskAiPlayers();
                if (int.Parse(CountOfAiPlayers ?? "0") < int.Parse(State.RulesDictionary["MaximumPlayers"]))
                {
                    AskRealPlayers();
                }

                EnterYesOrNo();
            }
            else if (typeOfRules == "c")
            {
                Console.WriteLine(">>> Playing by custom rules <<<" + "\n");

                do
                {
                    Console.Write("How many players in total would you like to have? ");
                    var input = Console.ReadLine();
                    if (input == null || !ValidateNumericInput(input, out var maxPlayers, 2, 35)) continue;
                    _dictionary["MaximumPlayers"] = maxPlayers.ToString();
                    break;
                } while (true);

                do
                {
                    Console.Write("How many cards each player has? ");
                    var input = Console.ReadLine();
                    if (input == null || !ValidateNumericInput(input, out var cardsOnHand, 3, 10)) continue;
                    _dictionary["CardsOnHand"] = cardsOnHand.ToString();
                    break;
                } while (true);

                do
                {
                    Console.Write("Do you want to have wild cards in the game? (y/n) ");
                    var input = Console.ReadLine();
                    if (input == "y")
                    {
                        _dictionary["DealWildCards"] = "true";
                        break;
                    }

                    if (input == "n")
                    {
                        _dictionary["DealWildCards"] = "false";
                        break;
                    }

                    Console.WriteLine(">>> Invalid input, try again <<<");
                } while (true);

                if (_dictionary["DealWildCards"] == "y")
                {
                    _dictionary["DealWildCards"] = "true";
                }
                else
                {
                    _dictionary["DealWildCards"] = "false";
                }

                do
                {
                    Console.Write("The game start clockwise? (y/n) ");
                    var input = Console.ReadLine();
                    if (input == "y")
                    {
                        _dictionary["isReverse"] = "false";
                        break;
                    }

                    if (input == "n")
                    {
                        _dictionary["isReverse"] = "true";
                        break;
                    }

                    Console.WriteLine(">>> Invalid input, try again <<<");
                } while (true);

                Console.WriteLine();

                Console.WriteLine("Now give points to cards: ");

                if (_dictionary["DealWildCards"] == "true")
                {
                    do
                    {
                        Console.Write("DrawFourValue? ");
                        var input = Console.ReadLine();
                        if (input == null || !ValidateNumericInput(input, out var drawFour, 1, 1000)) continue;
                        _dictionary["DrawFourValue"] = drawFour.ToString();
                        break;
                    } while (true);

                    do
                    {
                        Console.Write("WildValue? ");
                        var input = Console.ReadLine();
                        if (input == null || !ValidateNumericInput(input, out var wild, 1, 1000)) continue;
                        _dictionary["WildValue"] = wild.ToString();
                        break;
                    } while (true);

                    do
                    {
                        Console.Write("WildCustomizableValue? ");
                        var input = Console.ReadLine();
                        if (input == null || !ValidateNumericInput(input, out var wildCustomizable, 1, 1000)) continue;
                        _dictionary["WildCustomizableValue"] = wildCustomizable.ToString();
                        break;
                    } while (true);

                    do
                    {
                        Console.Write("WildShuffleHandsValue? ");
                        var input = Console.ReadLine();
                        if (input == null || !ValidateNumericInput(input, out var wildShuffleHands, 1, 1000)) continue;
                        _dictionary["WildShuffleHandsValue"] = wildShuffleHands.ToString();
                        break;
                    } while (true);
                }

                do
                {
                    Console.Write("DrawTwoValue? ");
                    var input = Console.ReadLine();
                    if (input == null || !ValidateNumericInput(input, out var drawTwo, 1, 1000)) continue;
                    _dictionary["DrawTwoValue"] = drawTwo.ToString();
                    break;
                } while (true);

                do
                {
                    Console.Write("ReverseValue? ");
                    var input = Console.ReadLine();
                    if (input == null || !ValidateNumericInput(input, out var reverse, 1, 1000)) continue;
                    _dictionary["ReverseValue"] = reverse.ToString();
                    break;
                } while (true);

                do
                {
                    Console.Write("SkipValue? ");
                    var input = Console.ReadLine();
                    if (input == null || !ValidateNumericInput(input, out var skip, 1, 1000)) continue;
                    _dictionary["SkipValue"] = skip.ToString();
                    break;
                } while (true);

                do
                {
                    Console.Write("NineValue? ");
                    var input = Console.ReadLine();
                    if (input == null || !ValidateNumericInput(input, out var nine, 1, 1000)) continue;
                    _dictionary["NineValue"] = nine.ToString();
                    break;
                } while (true);

                do
                {
                    Console.Write("EightValue? ");
                    var input = Console.ReadLine();
                    if (input == null || !ValidateNumericInput(input, out var eight, 1, 1000)) continue;
                    _dictionary["EightValue"] = eight.ToString();
                    break;
                } while (true);

                do
                {
                    Console.Write("SevenValue? ");
                    var input = Console.ReadLine();
                    if (input == null || !ValidateNumericInput(input, out var seven, 1, 1000)) continue;
                    _dictionary["SevenValue"] = seven.ToString();
                    break;
                } while (true);

                do
                {
                    Console.Write("SixValue? ");
                    var input = Console.ReadLine();
                    if (input == null || !ValidateNumericInput(input, out var six, 1, 1000)) continue;
                    _dictionary["SixValue"] = six.ToString();
                    break;
                } while (true);

                do
                {
                    Console.Write("FiveValue? ");
                    var input = Console.ReadLine();
                    if (input == null || !ValidateNumericInput(input, out var five, 1, 1000)) continue;
                    _dictionary["FiveValue"] = five.ToString();
                    break;
                } while (true);

                do
                {
                    Console.Write("FourValue? ");
                    var input = Console.ReadLine();
                    if (input == null || !ValidateNumericInput(input, out var four, 1, 1000)) continue;
                    _dictionary["FourValue"] = four.ToString();
                    break;
                } while (true);

                do
                {
                    Console.Write("ThreeValue? ");
                    var input = Console.ReadLine();
                    if (input == null || !ValidateNumericInput(input, out var three, 1, 1000)) continue;
                    _dictionary["ThreeValue"] = three.ToString();
                    break;
                } while (true);

                do
                {
                    Console.Write("TwoValue? ");
                    var input = Console.ReadLine();
                    if (input == null || !ValidateNumericInput(input, out var two, 1, 1000)) continue;
                    _dictionary["TwoValue"] = two.ToString();
                    break;
                } while (true);

                do
                {
                    Console.Write("OneValue? ");
                    var input = Console.ReadLine();
                    if (input == null || !ValidateNumericInput(input, out var one, 1, 1000)) continue;
                    _dictionary["OneValue"] = one.ToString();
                    break;
                } while (true);

                do
                {
                    Console.Write("ZeroValue? ");
                    var input = Console.ReadLine();
                    if (input == null || !ValidateNumericInput(input, out var zero, 1, 1000)) continue;
                    _dictionary["ZeroValue"] = zero.ToString();
                    break;
                } while (true);

                do
                {
                    Console.Write("What score must be achieved to win the game? ");
                    var input = Console.ReadLine();
                    if (input == null || !ValidateNumericInput(input, out var score, 1, 100000)) continue;
                    _dictionary["Score"] = score.ToString();
                    break;
                } while (true);

                State.RulesDictionary = _dictionary;

                AskAiPlayers();

                if (int.Parse(CountOfAiPlayers ?? "0") < int.Parse(State.RulesDictionary["MaximumPlayers"]))
                {
                    AskRealPlayers();
                }

                EnterYesOrNo();
            }
            else
            {
                Console.WriteLine(">>> Undefined shortcut <<<" + "\n");
                continue;
            }

            break;
        }
    }

    private void AskAiPlayers()
    {
        try
        {
            Console.Write("How many players are AI? ");
            CountOfAiPlayers = Console.ReadLine();
            var countOfAiPlayers = int.Parse(CountOfAiPlayers ?? "0");

            if (countOfAiPlayers < 0 || countOfAiPlayers > int.Parse(State.RulesDictionary["MaximumPlayers"]))
            {
                Console.WriteLine(">>> Please, enter number of players between 0 and " +
                                  State.RulesDictionary["MaximumPlayers"] + " <<<");
                AskAiPlayers();
            }
        }
        catch (Exception)
        {
            Console.WriteLine(">>> Invalid input <<<");
            AskAiPlayers();
        }
    }

    private void AskRealPlayers()
    {
        try
        {
            Console.Write("How many players are real people? ");
            CountOfRealPlayers = Console.ReadLine();
            var countOfRealPlayers = int.Parse(CountOfRealPlayers ?? "0");
            var countOfPlayers = int.Parse(CountPlayers());
            var countOfAiPlayers = int.Parse(CountOfAiPlayers ?? "0");

            if (countOfPlayers > int.Parse(State.RulesDictionary["MaximumPlayers"]))
            {
                Console.WriteLine(
                    $">>> Now you can enter up to {int.Parse(State.RulesDictionary["MaximumPlayers"]) - countOfAiPlayers} real players <<<");
                AskRealPlayers();
            }
            else if (countOfAiPlayers + countOfRealPlayers < 2)
            {
                Console.WriteLine(">>> There must be at least 2 players. Try again <<<");
                AskAiPlayers();
                AskRealPlayers();
            }
        }
        catch (Exception)
        {
            Console.WriteLine(">>> Invalid input <<<");
            AskRealPlayers();
        }
    }

    private string CountPlayers()
    {
        var countOfAiPlayers = int.Parse(CountOfAiPlayers ?? "0");
        var countOfRealPlayers = int.Parse(CountOfRealPlayers ?? "0");
        var countOfPlayers = $"{countOfRealPlayers + countOfAiPlayers}";
        return countOfPlayers;
    }

    private void SetNamesToRealPlayers(string name)
    {
        State.Players.Add(new Player(PlayerType.RealPerson, name));
    }

    private void SetNamesToAi(int countOfPlayers, int countOfAi)
    {
        if (countOfPlayers > 0)
        {
            for (int i = 1; i < countOfAi + 1; i++)
            {
                State.Players.Add(new Player(PlayerType.Ai, $"AI{i}"));
            }
        }
    }

    private void EnterYesOrNo()
    {
        while (true)
        {
            CountOfAiPlayers ??= "0";
            CountOfRealPlayers ??= "0";

            Console.Write($">>> You've chosen {CountOfAiPlayers} AI players and {CountOfRealPlayers} real players. " +
                          $"Total is {CountPlayers()} players. Is it correct? (y/n) <<<" + " ");

            var isCorrectTotalInput = Console.ReadLine();

            if (isCorrectTotalInput?.ToLower() == "y")
            {
                Console.WriteLine("\n");
                Console.WriteLine("1) START");
                Console.WriteLine("2) BACK");
                Console.WriteLine("\n");
                Console.Write("Your choice: ");
                _userShortcutChoice = Console.ReadLine();
                EnterStartOrBack();
                Console.WriteLine(MainMenu.Separator + "\n");
            }
            else if (isCorrectTotalInput?.ToLower() == "n")
            {
                Console.Clear();
                var menu = new MenuPlay(GameRepo, State);
                menu.DrawPlayMenu();
            }
            else
            {
                Console.WriteLine(">>> Invalid input <<<");
                continue;
            }

            break;
        }
    }

    private void EnterStartOrBack()
    {
        if (_userShortcutChoice == "1") // start
        {
            Console.Clear();
            var countOfRealPlayers = int.Parse(CountOfRealPlayers ?? "0");
            var countOfAi = int.Parse(CountOfAiPlayers ?? "0");
            for (int i = 1; i < countOfRealPlayers + 1; i++)
            {
                Console.Write($"Enter name for real player {i}: ");
                var name = Console.ReadLine();
                SetNamesToRealPlayers(name ?? "0");
            }

            SetNamesToAi(int.Parse(CountPlayers()), countOfAi);

            Console.WriteLine("\n");
        }
        else if (_userShortcutChoice == "2") // back
        {
            Console.Clear();
            var menu = new MainMenu(GameRepo);
            menu.DrawMainMenu();
        }
        else
        {
            Console.Clear();
            Console.WriteLine(">>> Undefined shortcut <<<" + "\n");
            EnterYesOrNo();
        }
    }

    private bool PlayerWonTheGame()
    {
        Console.Clear();
        foreach (var player in State.Players)
        {
            if (player.Score >= int.Parse(State.RulesDictionary["Score"]))
            {
                Console.WriteLine("-------------------- GAME ---------------------" + "\n");

                Console.WriteLine(
                    $"Congratulations to {player.Name} on your win with {player.Score} points! Well done!" + "\n");
                Console.Write("Enter 'm' to go to the main menu ");
                var answer = Console.ReadLine();
                if (answer == "m")
                {
                    Console.Clear();
                    var menu = new MainMenu(GameRepo);
                    menu.DrawMainMenu();
                    return true;
                }
                else
                {
                    Console.WriteLine(">>> Invalid input, try again <<<");
                    PlayerWonTheGame();
                }

                return false;
            }
        }

        return false;
    }

    private void DrawNextPlayerMenu()
    {
        Console.Clear();
        while (true)
        {
            Console.WriteLine("-------------------- GAME ---------------------" + "\n");
            Console.WriteLine($"It's now player's {State.CurrentPlayer.Name} turn" + "\n");
            Console.Write("Enter 'c' to continue ");

            if (State.CurrentPlayer.PlayerType == PlayerType.RealPerson)
            {
                var isReadyToPlay = Console.ReadLine();
                if (isReadyToPlay != "c")
                {
                    Console.Clear();
                    Console.WriteLine(">>> Invalid input, try again <<<");
                    continue;
                }
            }

            break;
        }
    }

    private bool DrawRoundEndMenu()
    {
        if (State.CurrentPlayer.Hand.Count == 0)
        {
            foreach (var player in State.Players)
            {
                foreach (var card in player.Hand)
                {
                    State.CurrentPlayer.Score += card.Points;
                    if (State.CurrentPlayer.Score >= 500)
                    {
                        return false;
                    }
                }
            }

            Console.WriteLine("-------------------- GAME ---------------------" + "\n");
            Console.WriteLine(
                $"Winner in this round: {State.CurrentPlayer.Name} with {State.CurrentPlayer.Score} points" + "\n");

            Console.Write("Enter 'x' to continue ");

            do
            {
                var isReadyToPlay = Console.ReadLine();

                if (isReadyToPlay == "x")
                {
                    Console.Clear();
                    break;
                }

                Console.WriteLine(">>> Invalid input <<<");
                Console.Write("Enter 'x' to continue ");
            } while (true);

            return true;
        }

        return false;
    }
}