using UnityEngine;

public class LightSwitch : MonoBehaviour, IInteractable
{
    [SerializeField] private Light targetLight;
    [SerializeField] private Renderer switchRenderer;
    [SerializeField] private AudioSource audioSource;


    private bool isOn = false;

    private void Start()
    {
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
        targetLight.enabled = isOn;
        switchRenderer.material.SetColor("_EmissionColor", isOn ? Color.white : Color.black);
    }
}
