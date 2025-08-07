using System;
using System.Collections;
using UnityEngine;

public class testreaction : MonoBehaviour
{
    void OnEnable()
    {
        ActionSystem.SubscribeReaction<testGA>(logNumberPre, ReactionTiming.PRE);
        ActionSystem.AttachPerformer<testGA>(testPerformer);

        StartCoroutine(PerformWhenReady(new testGA(1, gameObject)));
        StartCoroutine(PerformWhenReady(new testGA(2, gameObject)));        

    }

    IEnumerator PerformWhenReady(testGA testGA)
    {
        while (ActionSystem.Instance.isPerforming)
        {
            yield return new WaitForSeconds(1);
        }
        ActionSystem.Instance.Perform(testGA);
        
    }

    void OnDisable()
    {
        ActionSystem.UnsubscribeReaction<testGA>(logNumberPre, ReactionTiming.PRE);
        ActionSystem.DetachPerformer<testGA>();
        
    }

    void logNumberPre(testGA testGA)
    {
        if (gameObject.name == testGA.Target.name)
        Debug.Log(testGA.X + "pre" + testGA.Target.name);
    }

    IEnumerator testPerformer(testGA testGA)
    {
        Debug.Log("start");
        yield return new WaitForSeconds(testGA.X);
        Debug.Log($"{testGA.X} sec passed, from {testGA.Target.name}");
    }

}

public class testGA : GameAction
{
    public int X { get; private set; }
    public GameObject Target { get; private set; }
    public testGA(int x, GameObject target)
    {
        X = x;
        Target = target;
    }
}