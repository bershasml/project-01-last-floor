
using System.Collections;
using UnityEngine;

public class ShadowEncounter : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private GameObject shadowGuard;
    [SerializeField] private Transform lookTarget;
    [SerializeField] private LightSwitch lightSwitch;
    [SerializeField] private AudioSource appearanceAudio;

    [SerializeField] private float disappearDelay = 1f;

    private bool encounterStarted = false;
    private bool detected = false;
    private float lookTime = 0f;

    private void Start()
    {
        shadowGuard.SetActive(false);
    }

    public void Begin()
    {
        if (encounterStarted)
        {
            return;
        }
        encounterStarted = true;
        shadowGuard.SetActive(true);
        Debug.Log("Shadow spawned");
    }

    private void Update()
    {
        if (!encounterStarted || detected)
        {
            return;
        }
        Vector3 position = playerCamera.WorldToViewportPoint(lookTarget.position);
        bool isLooking =
            position.z > 0f &&
            position.x > 0.35f &&
            position.x < 0.65f &&
            position.y > 0.25f &&
            position.y < 0.75f;
        if (!isLooking)
        {
            lookTime = 0f;
            return;
        }
        lookTime += Time.deltaTime;
        if (lookTime >= 0.15f)
        {
            detected = true;
            Debug.Log("Shadow detected");
            appearanceAudio.Play();
            StartCoroutine(Disappear());
        }
    }

    private IEnumerator Disappear()
    {
        yield return new WaitForSeconds(disappearDelay);
        shadowGuard.SetActive(false);
        lightSwitch.RestoreAndTurnOn();
        Debug.Log("Shadow disappeared");
    }
}
