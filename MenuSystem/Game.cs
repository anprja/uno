using DAL;
using Domain;
using SaveSystem;

namespace MenuSystem;

public class Game(GameState state, IGameRepository gameRepo)
{
    private GameState State { get; } = state;
    private string? _userChoice;
    private string? _gameName;

    private static List<Card> ShuffleCardsInDeck(List<Card> deck)
    {
        Random r = new();
        return deck.OrderBy(_ => r.Next()).ToList();
    }

    public Player GetActivePlayer()
    {
        return State.Players[State.CurrentPlayerIndex];
    }

    private void FirstAction()
    {
        State.CurrentPlayer = GetActivePlayer();

        if (State.DiscardPile.Last().CardValue.Equals(CardValue.DrawTwo))
        {
            MoveToNextPlayer();
            for (int j = 0; j < 2; j++)
            {
                State.CurrentPlayer.Hand.Add(State.Deck.Last());
                State.Deck.Remove(State.Deck.Last());
            }
        }
        else if (State.DiscardPile.Last().CardValue.Equals(CardValue.DrawFour))
        {
            MoveToNextPlayer();
            for (int j = 0; j < 4; j++)
            {
                State.CurrentPlayer.Hand.Add(State.Deck.Last());
                State.Deck.Remove(State.Deck.Last());
            }
        }
        else if (State.DiscardPile.Last().CardValue.Equals(CardValue.Skip))
        {
            MoveToNextPlayer();
        }
        else if (State.DiscardPile.Last().CardValue.Equals(CardValue.Reverse))
        {
            State.IsReverse = !State.IsReverse;
        }

        MoveToNextPlayer();
    }

    public void UserChoice(bool secondChoice = false)
    {
        if (State.Deck.Count == 0)
        {
            ShuffleDiscardPile();
        }

        DrawMenu();

        var cards = CreateCardDictionary();

        if (!secondChoice)
        {
            Console.WriteLine("t) Take new card" + "\n");
            Console.WriteLine("j) Save to json");
            Console.WriteLine("d) Save to database");
        }

        if (secondChoice)
        {
            Console.WriteLine("s) Skip your turn");
        }

        Console.WriteLine();

        var validInput = false;

        while (!validInput)
        {
            Console.Write("Your choice: ");

            if (State.CurrentPlayer.PlayerType == PlayerType.RealPerson)
            {
                State.CurrentPlayer.HasDeclaredUno = false;
                _userChoice = Console.ReadLine();

                for (int i = 1; i < State.CurrentPlayer.Hand.Count + 1; i++)
                {
                    if (_userChoice == $"{i}")
                    {
                        if (CanPlayCard(cards[i.ToString()]))
                        {
                            State.CurrentPlayer.Hand.Remove(cards[i.ToString()]);

                            if (State.CurrentPlayer.Hand.Count == 1)
                            {
                                var answer = Console.ReadLine();
                                if (answer?.ToLower() == "uno")
                                {
                                    State.CurrentPlayer.HasDeclaredUno = true;
                                }
                            }

                            if (State.CurrentPlayer.Hand.Count == 1 && !State.CurrentPlayer.HasDeclaredUno)
                            {
                                if (State.Deck.Count < 2)
                                {
                                    ShuffleDiscardPile();
                                }

                                State.CurrentPlayer.Hand.Add(State.Deck.Last());
                                State.Deck.Remove(State.Deck.Last());
                                State.CurrentPlayer.Hand.Add(State.Deck.Last());
                                State.Deck.Remove(State.Deck.Last());
                            }

                            if (cards[i.ToString()].CardValue.Equals(CardValue.DrawTwo))
                            {
                                MoveToNextPlayer();
                                if (State.Deck.Count < 2)
                                {
                                    ShuffleDiscardPile();
                                }

                                for (int j = 0; j < 2; j++)
                                {
                                    State.CurrentPlayer.Hand.Add(State.Deck.Last());
                                    State.Deck.Remove(State.Deck.Last());
                                }
                            }
                            else if (cards[i.ToString()].CardValue.Equals(CardValue.DrawFour))
                            {
                                State.CurrentPlayer.Hand.Remove(cards[i.ToString()]);
                                Console.Clear();
                                cards[i.ToString()].CardColor = AskWildCardColor();
                                MoveToNextPlayer();
                                if (State.Deck.Count < 4)
                                {
                                    ShuffleDiscardPile();
                                }

                                for (int j = 0; j < 4; j++)
                                {
                                    State.CurrentPlayer.Hand.Add(State.Deck.Last());
                                    State.Deck.Remove(State.Deck.Last());
                                }
                            }
                            else if (cards[i.ToString()].CardValue.Equals(CardValue.Skip))
                            {
                                State.CurrentPlayer.Hand.Remove(cards[i.ToString()]);
                                MoveToNextPlayer();
                            }
                            else if (cards[i.ToString()].CardValue.Equals(CardValue.Reverse))
                            {
                                State.CurrentPlayer.Hand.Remove(cards[i.ToString()]);
                                State.IsReverse = !State.IsReverse;
                            }
                            else if (cards[i.ToString()].CardValue.Equals(CardValue.Wild))
                            {
                                State.CurrentPlayer.Hand.Remove(cards[i.ToString()]);
                                Console.Clear();
                                cards[i.ToString()].CardColor = AskWildCardColor();
                            }
                            else if (cards[i.ToString()].CardValue.Equals(CardValue.WildShuffleHands))
                            {
                                State.CurrentPlayer.Hand.Remove(cards[i.ToString()]);
                                List<Card> newDeck = new List<Card>();
                                foreach (var player in State.Players)
                                {
                                    foreach (var card in player.Hand)
                                    {
                                        newDeck.Add(card);
                                    }
                                }

                                newDeck = ShuffleCardsInDeck(newDeck);
                                ShufflePlayersHands(newDeck);
                                Console.Clear();
                                cards[i.ToString()].CardColor = AskWildCardColor();
                            }
                            else if (cards[i.ToString()].CardValue.Equals(CardValue.WildCustomizable))
                            {
                                State.CurrentPlayer.Hand.Remove(cards[i.ToString()]);
                                Console.Clear();
                                cards[i.ToString()].CardColor = AskWildCardColor();
                                Console.Clear();
                                cards[i.ToString()].CardValue = AskAction();
                            }

                            State.DiscardPile.Add(cards[i.ToString()]);
                            cards.Remove(cards[i.ToString()]);

                            MoveToNextPlayer();
                            validInput = true;
                            break;
                        }
                    }
                }
            }
            else if (State.CurrentPlayer.PlayerType == PlayerType.Ai)
            {
                var playCardAi = PlayCardAi();
                if (playCardAi != null)
                {
                    State.CurrentPlayer.Hand.Remove(playCardAi);

                    if (playCardAi.CardValue.Equals(CardValue.DrawTwo))
                    {
                        MoveToNextPlayer();
                        if (State.Deck.Count < 2)
                        {
                            ShuffleDiscardPile();
                        }

                        for (int j = 0; j < 2; j++)
                        {
                            State.CurrentPlayer.Hand.Add(State.Deck.Last());
                            State.Deck.Remove(State.Deck.Last());
                        }
                    }
                    else if (playCardAi.CardValue.Equals(CardValue.DrawFour))
                    {
                        State.CurrentPlayer.Hand.Remove(playCardAi);
                        Console.Clear();
                        playCardAi.CardColor = AskWildCardColor();
                        MoveToNextPlayer();
                        if (State.Deck.Count < 4)
                        {
                            ShuffleDiscardPile();
                        }

                        for (int j = 0; j < 4; j++)
                        {
                            State.CurrentPlayer.Hand.Add(State.Deck.Last());
                            State.Deck.Remove(State.Deck.Last());
                        }
                    }
                    else if (playCardAi.CardValue.Equals(CardValue.Skip))
                    {
                        State.CurrentPlayer.Hand.Remove(playCardAi);
                        MoveToNextPlayer();
                    }
                    else if (playCardAi.CardValue.Equals(CardValue.Reverse))
                    {
                        State.CurrentPlayer.Hand.Remove(playCardAi);
                        State.IsReverse = !State.IsReverse;
                    }
                    else if (playCardAi.CardValue.Equals(CardValue.Wild))
                    {
                        State.CurrentPlayer.Hand.Remove(playCardAi);
                        Console.Clear();
                        playCardAi.CardColor = AskWildCardColor();
                    }
                    else if (playCardAi.CardValue.Equals(CardValue.WildShuffleHands))
                    {
                        State.CurrentPlayer.Hand.Remove(playCardAi);
                        List<Card> newDeck = new List<Card>();
                        foreach (var player in State.Players)
                        {
                            foreach (var card in player.Hand)
                            {
                                newDeck.Add(card);
                            }
                        }

                        newDeck = ShuffleCardsInDeck(newDeck);
                        ShufflePlayersHands(newDeck);
                        Console.Clear();
                        playCardAi.CardColor = AskWildCardColor();
                    }
                    else if (playCardAi.CardValue.Equals(CardValue.WildCustomizable))
                    {
                        State.CurrentPlayer.Hand.Remove(playCardAi);
                        Console.Clear();
                        playCardAi.CardColor = AskWildCardColor();
                        Console.Clear();
                        playCardAi.CardValue = AskAction();
                    }

                    State.DiscardPile.Add(playCardAi);
                    cards.Remove(playCardAi);
                    MoveToNextPlayer();
                    validInput = true;
                }
            }

            if (!secondChoice)
            {
                if (_userChoice == "t" ||
                    State.CurrentPlayer.PlayerType == PlayerType.Ai && PlayCardAi() == null)
                {
                    if (State.Deck.Count < 1)
                    {
                        ShuffleDiscardPile();
                    }

                    State.CurrentPlayer.Hand.Add(State.Deck.Last());
                    State.Deck.Remove(State.Deck.Last());
                    validInput = true;
                    UserChoice(true);
                }
                else if (_userChoice == "j")
                {
                    Console.Write("Enter your game name: ");
                    _gameName = Console.ReadLine();
                    if (string.IsNullOrEmpty(_gameName))
                    {
                        _gameName = $"{new Random().Next(1000000)}";
                    }

                    GameSaving.Save(State.Players, State.Deck, State.DiscardPile, State.CurrentPlayer,
                        State.CurrentPlayerIndex, State.IsReverse, _gameName, State.RulesDictionary);
                    Console.WriteLine("Game saved!");
                    validInput = true;
                }
                else if (_userChoice == "d")
                {
                    gameRepo.Save(State.Id, State);
                    Console.WriteLine("Game saved!");
                    validInput = true;
                }
                else if (int.TryParse(_userChoice, out _))
                {
                    Console.WriteLine(">>> You cannot play this card at the moment <<<");
                }
                else
                {
                    Console.WriteLine(">>> Invalid input <<<");
                }
            }
            else if (secondChoice)
            {
                if (_userChoice == "s" ||
                    (State.CurrentPlayer.PlayerType == PlayerType.Ai && PlayCardAi() == null))
                {
                    validInput = true;
                    MoveToNextPlayer();
                }
                else if (int.TryParse(_userChoice, out _))
                {
                    Console.WriteLine(">>> You cannot play this card at the moment <<<");
                }
                else
                {
                    Console.WriteLine(">>> Invalid input <<<");
                }
            }
        }
    }

    private Dictionary<dynamic, dynamic> CreateCardDictionary()
    {
        Dictionary<dynamic, dynamic> cards = new Dictionary<dynamic, dynamic>();

        for (int i = 0; i < State.CurrentPlayer.Hand.Count; i++)
        {
            Console.WriteLine(
                $"{i + 1}) {State.CurrentPlayer.Hand[i].CardColor} {State.CurrentPlayer.Hand[i].CardValue}");
            cards.Add($"{i + 1}", State.CurrentPlayer.Hand[i]);
        }

        return cards;
    }


    public void NewGame()
    {
        GiveCardsToPlayers();
        FirstAction();
    }

    private void ShuffleDiscardPile()
    {
        List<Card> deckAndDiscard = new List<Card>(State.Deck);
        deckAndDiscard.AddRange(State.DiscardPile);

        State.Deck = ShuffleCardsInDeck(deckAndDiscard);
        State.DiscardPile.Clear();
        State.DiscardPile.Add(State.Deck.Last());
        State.Deck.Remove(State.Deck.Last());
    }

    public void GiveCardsToPlayers()
    {
        State.CurrentPlayerIndex = 0;
        State.CurrentPlayer = GetActivePlayer();
        State.IsReverse = Convert.ToBoolean(State.RulesDictionary["isReverse"]);
        State.DiscardPile.Clear();
        State.Deck.Clear();

        CreateDeck();
        State.Deck = ShuffleCardsInDeck(State.Deck);

        foreach (var player in State.Players)
        {
            player.Hand.Clear();
        }

        foreach (var player in State.Players)
        {
            for (int j = 0; j < int.Parse(State.RulesDictionary["CardsOnHand"]); j++)
            {
                player.Hand.Add(State.Deck.Last());
                State.Deck.Remove(State.Deck.Last());
            }
        }

        State.DiscardPile.Add(State.Deck.Last());
        State.Deck.Remove(State.Deck.Last());
    }

    private void ShufflePlayersHands(List<Card> cards)
    {
        var i = 0;
        foreach (var player in State.Players)
        {
            player.Hand.Clear();
        }

        while (cards.Count != 0)
        {
            State.Players[i].Hand.Add(cards.Last());
            cards.Remove(cards.Last());
            i++;
            i %= State.Players.Count; // if there are 4 players, it won't go to player 5, but to the first one again
        }
    }

    private void CreateDeck()
    {
        CardColor[] colors = [CardColor.Red, CardColor.Blue, CardColor.Green, CardColor.Yellow, CardColor.Wild];
        CardValue[] values =
        [
            CardValue.Zero, CardValue.One, CardValue.Two, CardValue.Three, CardValue.Four, CardValue.Five,
            CardValue.Six, CardValue.Seven, CardValue.Eight, CardValue.Nine, CardValue.Reverse, CardValue.Skip,
            CardValue.DrawTwo, CardValue.DrawFour, CardValue.Wild, CardValue.WildShuffleHands,
            CardValue.WildCustomizable
        ];
        foreach (var value in values)
        {
            foreach (var color in colors)
            {
                if (value != CardValue.Wild && value != CardValue.WildCustomizable &&
                    value != CardValue.WildShuffleHands && value != CardValue.DrawFour)
                {
                    if (color != CardColor.Wild)
                    {
                        State.Deck?.Add(new Card(color, value, GetCardPoints(value)));
                    }
                }

                if (value != CardValue.Zero && value != CardValue.Wild && value != CardValue.WildCustomizable &&
                    value != CardValue.WildShuffleHands && value != CardValue.DrawFour)
                {
                    if (color != CardColor.Wild)
                    {
                        State.Deck?.Add(new Card(color, value, GetCardPoints(value)));
                    }
                }

                if (State.RulesDictionary["DealWildCards"] == "true")
                {
                    if ((value == CardValue.Wild || value == CardValue.DrawFour) && color == CardColor.Wild)
                    {
                        State.Deck?.Add(new Card(color, value, GetCardPoints(value)));
                        State.Deck?.Add(new Card(color, value, GetCardPoints(value)));
                        State.Deck?.Add(new Card(color, value, GetCardPoints(value)));
                        State.Deck?.Add(new Card(color, value, GetCardPoints(value)));
                    }

                    if (value == CardValue.WildShuffleHands && color == CardColor.Wild)
                    {
                        State.Deck?.Add(new Card(CardColor.Wild, CardValue.WildShuffleHands, GetCardPoints(value)));
                    }

                    if (value == CardValue.WildCustomizable && color == CardColor.Wild)
                    {
                        State.Deck?.Add(new Card(CardColor.Wild, CardValue.WildCustomizable, GetCardPoints(value)));
                        State.Deck?.Add(new Card(CardColor.Wild, CardValue.WildCustomizable, GetCardPoints(value)));
                        State.Deck?.Add(new Card(CardColor.Wild, CardValue.WildCustomizable, GetCardPoints(value)));
                    }
                }
            }
        }
    }

    private int GetCardPoints(CardValue cardValue)
    {
        return cardValue switch
        {
            CardValue.DrawFour => int.Parse(State.RulesDictionary["DrawFourValue"]),
            CardValue.Wild => int.Parse(State.RulesDictionary["WildValue"]),
            CardValue.WildCustomizable => int.Parse(State.RulesDictionary["WildCustomizableValue"]),
            CardValue.WildShuffleHands => int.Parse(State.RulesDictionary["WildShuffleHandsValue"]),
            CardValue.Reverse => int.Parse(State.RulesDictionary["ReverseValue"]),
            CardValue.DrawTwo => int.Parse(State.RulesDictionary["DrawTwoValue"]),
            CardValue.Skip => int.Parse(State.RulesDictionary["SkipValue"]),
            CardValue.Nine => int.Parse(State.RulesDictionary["NineValue"]),
            CardValue.Eight => int.Parse(State.RulesDictionary["EightValue"]),
            CardValue.Seven => int.Parse(State.RulesDictionary["SevenValue"]),
            CardValue.Six => int.Parse(State.RulesDictionary["SixValue"]),
            CardValue.Five => int.Parse(State.RulesDictionary["FiveValue"]),
            CardValue.Four => int.Parse(State.RulesDictionary["FourValue"]),
            CardValue.Three => int.Parse(State.RulesDictionary["ThreeValue"]),
            CardValue.Two => int.Parse(State.RulesDictionary["TwoValue"]),
            CardValue.One => int.Parse(State.RulesDictionary["OneValue"]),
            CardValue.Zero => int.Parse(State.RulesDictionary["ZeroValue"]),
            _ => 0
        };
    }

    private CardColor AskWildCardColor()
    {
        Console.WriteLine("-------------------- GAME ---------------------" + "\n");
        Console.WriteLine("Choose new color for wild card: " + "\n");
        Console.WriteLine("1) Red");
        Console.WriteLine("2) Green");
        Console.WriteLine("3) Blue");
        Console.WriteLine("4) Yellow");
        Console.WriteLine("\n");
        Console.Write("Your choice: ");

        string? color;

        if (State.CurrentPlayer.PlayerType == PlayerType.RealPerson)
        {
            color = Console.ReadLine();
            if (color == null)
            {
                Console.Clear();
                Console.WriteLine(">>> Invalid input, try again <<<");
                AskWildCardColor();
            }
        }
        else
        {
            color = $"{new Random().Next(1, 5)}";
        }

        switch (color)
        {
            case "1":
                Console.Clear();
                return CardColor.Red;
            case "2":
                Console.Clear();
                return CardColor.Green;
            case "3":
                Console.Clear();
                return CardColor.Blue;
            case "4":
                Console.Clear();
                return CardColor.Yellow;
            default:
                Console.Clear();
                Console.WriteLine(">>> Invalid input, try again <<<");
                return AskWildCardColor();
        }
    }

    private CardValue AskAction()
    {
        Console.WriteLine("-------------------- GAME ---------------------" + "\n");
        Console.WriteLine("Choose action for your card: " + "\n");
        Console.WriteLine("1) Skip");
        Console.WriteLine("2) Reverse");
        Console.WriteLine("\n");
        Console.Write("Your choice: ");

        string? action;

        if (State.CurrentPlayer.PlayerType == PlayerType.RealPerson)
        {
            action = Console.ReadLine();
            if (action == null)
            {
                Console.Clear();
                Console.WriteLine(">>> Invalid input, try again <<<");
                AskAction();
            }
        }
        else
        {
            action = $"{new Random().Next(1, 3)}";
        }

        switch (action)
        {
            case "1":
                Console.Clear();
                return CardValue.Skip;
            case "2":
                Console.Clear();
                return CardValue.Reverse;
            default:
                Console.Clear();
                Console.WriteLine(">>> Invalid input, try again <<<");
                return AskAction();
        }
    }

    private bool CanPlayCard(Card card)
    {
        Card cardOnTable = State.DiscardPile.Last();

        if (cardOnTable.CardColor == card.CardColor || cardOnTable.CardValue == card.CardValue
                                                    || card.CardValue == CardValue.Wild
                                                    || cardOnTable.CardValue == CardValue.Wild
                                                    || card.CardValue == CardValue.WildShuffleHands
                                                    || card.CardColor == CardColor.Wild
                                                    || cardOnTable.CardColor == CardColor.Wild)
        {
            return true;
        }

        var count = 0;
        if (card.CardValue == CardValue.DrawFour)
        {
            foreach (var c in State.CurrentPlayer.Hand)
            {
                if (c.CardColor == cardOnTable.CardColor)
                {
                    count++;
                }
            }

            if (count == 0)
            {
                return true;
            }
        }

        return false;
    }

    private void DrawMenu()
    {
        Console.Clear();
        Console.WriteLine("-------------------- GAME ---------------------" + "\n");

        Console.WriteLine("Amount of players cards (and score): ");
        foreach (var player in State.Players)
        {
            Console.Write($"  | {player.Name}: {player.Hand.Count} ({player.Score})");
        }

        Console.Write("  |");
        Console.WriteLine("\n");

        Console.WriteLine("Current player: " + "\n" +
                          $"  | {State.CurrentPlayer.Name} | " + "\n");

        Console.WriteLine("Reverse: " + "\n" +
                          $"  | {State.IsReverse} | " + "\n");

        Console.WriteLine(
            "Current discard card: " + "\n" +
            $"  | {State.DiscardPile.Last().CardColor} {State.DiscardPile.Last().CardValue} |" +
            "\n");

        Console.WriteLine(">>> Choose card to play. Your cards: " + "\n");
    }

    private Card? PlayCardAi()
    {
        foreach (var card in State.CurrentPlayer.Hand)
        {
            if (CanPlayCard(card))
            {
                return card;
            }
        }

        return null;
    }

    private void MoveToNextPlayer()
    {
        if (!State.IsReverse)
        {
            State.CurrentPlayerIndex++;

            if (State.CurrentPlayerIndex >= State.Players.Count)
            {
                State.CurrentPlayerIndex = 0;
            }

            State.CurrentPlayer = GetActivePlayer();
        }
        else
        {
            State.CurrentPlayerIndex--;

            if (State.CurrentPlayerIndex < 0)
            {
                State.CurrentPlayerIndex = State.Players.Count - 1;
            }

            State.CurrentPlayer = GetActivePlayer();
        }
    }
}