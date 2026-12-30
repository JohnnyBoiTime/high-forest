using UnityEngine;
using TMPro;

// Manages all the objectives in the game.
public class ObjectiveManager : MonoBehaviour
{
    
    // Objects and current text for objective.
    public Objective[] objectives;
    public TMP_Text objectiveText;
    public int currentObjective = 0;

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

        if (currentObjective < objectives.Length)
        {
            objectiveText.text = objectives[currentObjective].description;
        }
    }



}
