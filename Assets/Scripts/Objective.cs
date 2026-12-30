using UnityEngine;
using UnityEngine.Events;

// Players objective.
[System.Serializable]
public class Objective
{
    public string description;
    public bool isComplete;
    public UnityEvent onComplete;
}
