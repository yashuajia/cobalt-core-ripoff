using UnityEngine;
using System.Collections.Generic;

public abstract class GameAction
{
    public static List<GameAction> PreActionQueue { get; private set; } = new();
    public static List<GameAction> PerformActionQueue { get; private set; } = new();
    public static List<GameAction> PostActionQueue { get; private set; } = new();

}
