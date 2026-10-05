using UnityEngine;

public class LightSwitch : MonoBehaviour, IInteractable
{
    [SerializeField] private Transform lightsParent;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private int emissionMaterialIndex = 3;

    private Light[] targetLights;
    private Renderer[] lightRenderers;
    private bool isOn = false;

    private void Start()
    {
        targetLights = lightsParent.GetComponentsInChildren<Light>(true);
        lightRenderers = lightsParent.GetComponentsInChildren<Renderer>(true);
        UpdateVisual();
    }

    public void Interact()
    {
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
}
