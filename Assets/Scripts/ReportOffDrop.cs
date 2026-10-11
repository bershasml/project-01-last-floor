using UnityEngine;

public class ReportDropOff : MonoBehaviour, IInteractable
{
    [SerializeField] private ObjectiveManager objectiveManager;
    [SerializeField] private GameObject deliveredReport;
    [SerializeField] private ComputerUI computerUI;

    private bool delivered = false;

    public void Interact()
    {
        if (delivered)
        {
            return;
        }
        delivered = true;
        computerUI.OnReportDelivered();
        deliveredReport.SetActive(true);
        gameObject.SetActive(false);
        objectiveManager.CompleteObjective("Return to your computer");
    }
}