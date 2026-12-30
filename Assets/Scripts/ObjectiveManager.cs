using UnityEngine;
using TMPro;

// Manages all the objectives in the game.
public class ObjectiveManager : MonoBehaviour
{
    
    // Objects and current text for objective.
    public Objective[] objectives;
    public int currentObjective = 0;

    // So we can update the UI with the current objectives text.
    public string GetObjectiveText
    {
        get
        {
            if (currentObjective < objectives.Length)
            {
                return objectives[currentObjective].description;
            }

            return string.Empty;
        }
    }

    void Start()
    {
    }

    public void CompleteCurrentObjective(int objectiveIndex)
    {
        
        // Invalid objective
        if (objectiveIndex != currentObjective || currentObjective >= objectives.Length)
        {
            return;
        }

        // Complete current objective and advance to the next one
        Objective objective = objectives[currentObjective];
        objective.isComplete = true;
        currentObjective++;
        objective.onComplete.Invoke();


    }



}
