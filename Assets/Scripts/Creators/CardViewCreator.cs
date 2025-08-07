using UnityEngine;

public class CardViewCreator : Singleton<CardViewCreator>
{
    [SerializeField] private CardView cardViewPrefab;

    public CardView CreateCardView(Card card, Vector3 position, Quaternion rotation, Transform parent = null)
    {
        CardView cardView = Instantiate(cardViewPrefab, position, rotation);
        cardView.SetUpCard(card);
        return cardView;
    }    
}