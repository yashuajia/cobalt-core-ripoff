using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public class CardView : MonoBehaviour
{
    [SerializeField] private TMP_Text cost;

    [SerializeField] private TMP_Text cardName;

    [SerializeField] private TMP_Text description;


    [SerializeField] private SpriteRenderer cardBackground;


    [SerializeField] private GameObject wrapper;

    [SerializeField] private SortingGroup sortingGroup;

    public Card Card { get; private set; }

    public void SetUpCard(Card card)
    {
        this.Card = card;
        cost.text = Card.Cost.ToString();
        cardName.text = Card.CardName;
        description.text = Card.Description;
    }

    public void SetSortingOrder(int order)
    {
        sortingGroup.sortingOrder = order;
    }

    public void SetSortingLayer(string layer)
    {
        sortingGroup.sortingLayerName = layer;
    }

    void OnMouseDown()
    {
        
    }


}
