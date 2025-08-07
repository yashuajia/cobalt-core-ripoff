using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Splines;
using DG.Tweening;
public class DrawedCardView : MonoBehaviour
{
    private readonly List<CardView> drawedCards = new();

    [SerializeField] private SplineContainer splineContainer;

    public IEnumerator AddCard(CardView cardView)
    {
        drawedCards.Add(cardView);
        yield return UpdateCardPositions(0.15f);

    }

    public IEnumerator UpdateCardPositions(float duration)
    {
        if (drawedCards.Count == 0)
        {
            yield break;
            //以后改成触发之后的事件啥的
        }

        float spacing = 1f / (drawedCards.Count + 1);

        Spline spline = splineContainer.Spline;

        for (int i = 0; i < drawedCards.Count; i++)
        {
            float pos = spacing * (i + 1);
            Vector3 splinePostion = spline.EvaluatePosition(pos);
            var forward = spline.EvaluateTangent(pos);
            var up = spline.EvaluateUpVector(pos);
            Quaternion rot = Quaternion.LookRotation(-up, Vector3.Cross(forward, up));
            //需要搞成（从屏幕里往外，屏幕往上）
            //up：屏幕从外往里，forward：沿spline往右
            //
            drawedCards[i].SetSortingLayer("DrawedCardView");
            drawedCards[i].SetSortingOrder(i);
            drawedCards[i].transform.DOMove(splinePostion + transform.position, duration);
            drawedCards[i].transform.DORotate(rot.eulerAngles, duration);

        }

        yield return new WaitForSeconds(duration);

    }
}