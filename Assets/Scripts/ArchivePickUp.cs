using UnityEngine;
using UnityEngine.Events;

public class ArchivePickUp : MonoBehaviour, IInteractable
{
    [SerializeField] ObjectiveManager objectiveManager;
    [SerializeField] UnityEvent onCollected;

    private bool collected = false;

    public void Interact()
    {
        if(collected)
        {
            return;
        }
        collected = true;
        objectiveManager.CompleteObjective("Return to your office");
        onCollected?.Invoke();
        gameObject.SetActive(false);
    }
}
