namespace Domain;

public class GameState
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public bool IsReverse { get; set; }
    public List<Card> Deck { get; set; } = [];
    public List<Card> DiscardPile { get; set; } = [];
    public int CurrentPlayerIndex { get; set; }

    public List<Player> Players { get; set; } = [];
    public Player CurrentPlayer { get; set; } = default!;
    public Dictionary<string, string> RulesDictionary { get; set; } = default!;
}