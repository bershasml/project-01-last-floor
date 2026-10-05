using UnityEngine;
using System.Collections;

public class RadioTowerBlink : MonoBehaviour
{
    [SerializeField] private float onTime = 0.4f;
    [SerializeField] private float offTime = 1.3f;

    private Renderer[] lights;
    private Material[] materials;
    private Color[] originalEmissionColors;

    void Start()
    {
        lights = GetComponentsInChildren<Renderer>();
        materials = new Material[lights.Length];
        originalEmissionColors = new Color[lights.Length];
        for (int i = 0; i < lights.Length; i++) 
        {
            materials[i] = lights[i].material;
            originalEmissionColors[i] = materials[i].GetColor("_EmissionColor");
        }
        StartCoroutine(Blink());
    }

    private IEnumerator Blink()
    {   
        while(true)
        {
            SetLights(true);
            yield return new WaitForSeconds(onTime);
            SetLights(false);
            yield return new WaitForSeconds(offTime);
        }
    }

    private void SetLights(bool isOn)
    {
        for (int i = 0; i < materials.Length; i++)
        {
            materials[i].SetColor("_EmissionColor", isOn ? originalEmissionColors[i] : Color.black);
        }
    }
}
