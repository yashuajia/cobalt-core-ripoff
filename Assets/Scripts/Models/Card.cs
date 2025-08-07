public class Card
{
    public string CardName => data.cardName;
    public int Cost { get; private set; }
    public string Description => data.description;

    private readonly CardData data;

    public Card(CardData Data)
    {
        data = Data;
        Cost = data.cost;
        //另外俩不需要因为是只读
    }


}