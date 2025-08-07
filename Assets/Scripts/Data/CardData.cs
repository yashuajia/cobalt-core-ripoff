using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/Card")]

public class CardData : ScriptableObject
{
    [field : SerializeField] public string cardName { get; private set; }
    [field : SerializeField] public int cost { get; private set; }
    [field : SerializeField] public string description { get; private set; }
}
