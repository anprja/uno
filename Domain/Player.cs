namespace Domain;

public class Player(PlayerType playerType, string name)
{
    public PlayerType PlayerType { get; set; } = playerType;
    public string Name { get; set; } = name;
    public List<Card> Hand { get; set; } = [];
    public bool HasDeclaredUno { get; set; } = false;
    public int Score { get; set; }
}