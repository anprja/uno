namespace Domain;

public class Card(CardColor cardColor, CardValue cardValue, int points)
{
    public CardColor CardColor { get; set; } = cardColor;
    public CardValue CardValue { get; set; } = cardValue;
    public int Points { get; set; } = points;
}
