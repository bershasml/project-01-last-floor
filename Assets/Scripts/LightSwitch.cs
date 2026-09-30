using UnityEngine;

public class LightSwitch : MonoBehaviour, IInteractable
{
    [SerializeField] private Light targetLight;

    private bool isOn = true;
    public void Interact()
    {
        isOn = !isOn;
        targetLight.enabled = isOn;
    }
}
