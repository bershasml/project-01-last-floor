using UnityEngine;

public class Computer : MonoBehaviour, IInteractable
{
    [SerializeField] private ComputerUI computerUI;

    public void Interact()
    {
        computerUI.Open();
    }
}
