using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public enum ReactionTiming { PRE, POST }

[DefaultExecutionOrder(-9999)]
public class ActionSystem : Singleton<ActionSystem>
{
    ///三步进行，
    /// 
    /// 
    private List<GameAction> actionQueue;

    public bool isPerforming { get; private set; } = false;

    private static readonly Dictionary<Type, List<Action<GameAction>>> preSubs = new();

    private static readonly Dictionary<Type, List<Action<GameAction>>> postSubs = new();

    private static readonly Dictionary<Type, Dictionary<Delegate, Action<GameAction>>> preWrapped = new();
    // performer不需要因为只有一个
    // type 指GameAction的type，用Delegate也就是传进来的Action<T>来索引，索引出原来存的wrappedReaction(属于Action<GameAction>)

    private static readonly Dictionary<Type, Dictionary<Delegate, Action<GameAction>>> postWrapped = new();
    private static readonly Dictionary<Type, Func<GameAction, IEnumerator>> performers = new();



    public static void AttachPerformer<T>(Func<T, IEnumerator> performer) where T : GameAction
    {
        Type type = typeof(T);
        IEnumerator wrappedPerformer(GameAction action) => performer((T)action);
        if (performers.ContainsKey(type))
        {
            performers[type] = wrappedPerformer;
        }
        else
        {
            performers.Add(type, wrappedPerformer);
        }

    }

    public static void DetachPerformer<T>() where T : GameAction
    {
        Type type = typeof(T);
        if (performers.ContainsKey(type)) performers.Remove(type);
        return;
    }

    public static void SubscribeReaction<T>(Action<T> reaction, ReactionTiming timing) where T : GameAction
    {
        Type type = typeof(T);
        Dictionary<Type, List<Action<GameAction>>> subs = timing == ReactionTiming.PRE ? preSubs : postSubs;
        void wrappedReaction(GameAction action) => reaction((T)action);
        if (!subs.ContainsKey(type)) subs.Add(type, new());
        subs[type].Add(wrappedReaction);

        var wrappers = timing == ReactionTiming.PRE ? preWrapped : postWrapped;
        if (!wrappers.ContainsKey(type)) wrappers.Add(type, new());
        wrappers[type].Add(reaction, wrappedReaction);
    }

    public static void UnsubscribeReaction<T>(Action<T> reaction, ReactionTiming timing) where T : GameAction
    {
        Type type = typeof(T);
        Dictionary<Type, List<Action<GameAction>>> subs = timing == ReactionTiming.PRE ? preSubs : postSubs;
        var wrappers = timing == ReactionTiming.PRE ? preWrapped : postWrapped;

        //注册和移除可以不是一个东西在干，不过移除时必须wrapper和action都移除

        // 1. 检查有没有注册过
        if (!wrappers.TryGetValue(type, out var map) ||
            !map.TryGetValue(reaction, out var wrapped))
            return;

        // 2.检测subs是否还有这个type的封装Action的list
        if (subs.TryGetValue(type, out var actions))
        {
            actions.Remove(wrapped);
            if (actions.Count == 0) subs.Remove(type);
        }

        // 3.移除wrapped对应action<T>的T里面的reaction做key的字典的wrappedReaction
        map.Remove(reaction);
        if (map.Count == 0) wrappers.Remove(type);

    }

    public void EnqueueAction(GameAction action)
    {
        actionQueue?.Add(action);
    }

    public void Perform(GameAction action, Action OnPerformFinished = null)
    {
        if (isPerforming) return;
        isPerforming = true;
        StartCoroutine(Flow(action, () =>
        {
            isPerforming = false;
            OnPerformFinished?.Invoke();
        }));
        // 不能这么写
        // StartCoroutine(Flow(action));
        // isPerforming = false;
        // OnPerformFinished?.Invoke();
    }

    private IEnumerator Flow(GameAction action, Action OnFlowFinished = null)
    {
        actionQueue = GameAction.PreActionQueue;
        PerformSubscribers(action, preSubs);
        yield return ProcessQueuedActions();

        actionQueue = GameAction.PerformActionQueue;
        yield return PerformPerformers(action, performers);
        yield return ProcessQueuedActions();

        actionQueue = GameAction.PostActionQueue;
        PerformSubscribers(action, postSubs);
        yield return ProcessQueuedActions();

        OnFlowFinished?.Invoke();
    }

    private void PerformSubscribers(GameAction action, Dictionary<Type, List<Action<GameAction>>> subs)
    {
        Type type = action.GetType();
        if (subs.TryGetValue(type, out var reactions))
        {
            foreach (var reaction in reactions)
            {
                reaction(action);
            }
        }
    }

    private IEnumerator ProcessQueuedActions()
    {
        while (actionQueue.Count > 0)
        {
            var next = actionQueue[0];
            actionQueue.RemoveAt(0);
            yield return Flow(next);
        }
    }

    private IEnumerator PerformPerformers(GameAction action, Dictionary<Type, Func<GameAction, IEnumerator>> performers)
    {
        Type type = action.GetType();
        if (performers.TryGetValue(type, out var performer))
        {
            yield return performer(action);
        }
        else
        {
            Debug.LogWarning($"No performer registed for ActionType {type}");
        }
    }


}
