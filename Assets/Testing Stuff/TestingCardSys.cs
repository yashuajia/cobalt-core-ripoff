using Unity.Mathematics;
using UnityEngine;

public class TestingCardSys : MonoBehaviour
{
    [SerializeField] private DrawedCardView drawedCardView;
    [SerializeField] private CardData cardData;
    void Start()
    {


    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Card card = new Card(cardData);
            Vector3 creatingPoint = transform.position;
            creatingPoint.y -= 3;
            CardView cardView = CardViewCreator.Instance.CreateCardView(card, creatingPoint, Quaternion.identity);
            StartCoroutine(drawedCardView.AddCard(cardView));
        }
    }
}