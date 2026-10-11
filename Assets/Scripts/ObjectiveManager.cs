using UnityEngine;
using TMPro;
using System;

public class ObjectiveManager : MonoBehaviour
{
    [SerializeField] private TMP_Text objectiveText;
    [SerializeField] private AudioSource taskCompleteSound;

    private void Start()
    {
        SetObjective("Finish the report");
    }

    public void SetObjective(string text)
    {
        objectiveText.text = text;
    }

    public void CompleteObjective(string nextObjective)
    {
        taskCompleteSound.Play();
        SetObjective(nextObjective);
    }
}
