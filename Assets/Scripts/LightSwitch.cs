using UnityEngine;
using UnityEngine.Events;

public class LightSwitch : MonoBehaviour, IInteractable
{
    [SerializeField] private Transform lightsParent;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private int emissionMaterialIndex = 3;
    [SerializeField] private UnityEvent onFirstBrokenPress;

    private bool firstBrokenPressHandled = false;

    private Light[] targetLights;
    private Renderer[] lightRenderers;
    private bool isOn = false;
    private bool isBroken = false;

    private void Start()
    {
        targetLights = lightsParent.GetComponentsInChildren<Light>(true);
        lightRenderers = lightsParent.GetComponentsInChildren<Renderer>(true);
        UpdateVisual();
    }

    public void Interact()
    {
        if(isBroken)
        {
            if (!firstBrokenPressHandled)
            {
                firstBrokenPressHandled = true;
                onFirstBrokenPress?.Invoke();
            }
            return;
        }
        isOn = !isOn;
        UpdateVisual();
        audioSource.Play();
    }

    private void UpdateVisual()
    {
        foreach(Light light in targetLights) {
            light.enabled = isOn;
        }
        foreach (Renderer renderer in lightRenderers)
        {
            Material[] materials = renderer.materials;

            if (materials.Length > emissionMaterialIndex)
            {
                materials[emissionMaterialIndex].SetColor(
                    "_EmissionColor",
                    isOn ? Color.white : Color.black
                );
            }
        }
    }

    public void BreakAndTurnOff()
    {
        isBroken = true;
        isOn = false;
        firstBrokenPressHandled = false;
        UpdateVisual();
    }

    public void RestoreAndTurnOn()
    {
        isBroken = false;
        isOn = true;
        UpdateVisual();
    }
}
