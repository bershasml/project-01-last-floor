using UnityEngine;
using System.Collections;

public class Door : MonoBehaviour, IInteractable
{
    [SerializeField] private float openAngle = 90f;
    [SerializeField] private float openSpeed = 2f;
    [SerializeField] private AudioSource audioSource;

    private bool isOpen = false;

    private Quaternion closedRotation;
    private Quaternion openRotation;

    private Coroutine rotateCoroutine;

    private void Start()
    {
        closedRotation = transform.localRotation;
        openRotation = closedRotation * Quaternion.Euler(0f, openAngle, 0f);
    }

    private void Update()
    {
        Quaternion targetRotation = isOpen ? openRotation : closedRotation;
        transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRotation, openSpeed * Time.deltaTime);
    }

    public void Interact()
    {
        isOpen = !isOpen;
        if(rotateCoroutine != null)
        {
            StopCoroutine(rotateCoroutine);
        }
        audioSource.Play();
        Quaternion targetRotation = isOpen ? openRotation : closedRotation;
        rotateCoroutine = StartCoroutine(RotateDoor(targetRotation));
    }

    private IEnumerator RotateDoor(Quaternion targetRotation)
    {
        while(Quaternion.Angle(transform.localRotation, targetRotation) > 0.1f) {
            transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRotation, openSpeed * Time.deltaTime);
            yield return null;
        }
        transform.localRotation = targetRotation;
        rotateCoroutine = null;
    }
}
