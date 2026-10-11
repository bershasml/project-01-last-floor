using UnityEngine;

public class PrintedReport : MonoBehaviour, IInteractable
{
    [SerializeField] private ObjectiveManager objectiveManager;
    [SerializeField] private GameObject reportDropOff;

    private bool pickedUp = false;

    public void Interact()
    {
        if (pickedUp)
        {
            return;
        }
        pickedUp = true;
        reportDropOff.SetActive(true);
        objectiveManager.CompleteObjective( "Deliver the report to the director's office");
        gameObject.SetActive(false);
    }
}