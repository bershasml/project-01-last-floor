using TMPro;
using UnityEngine;

public class InteractionUI : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] TMP_Text interactionPrompt;

    private void Update()
    {
        interactionPrompt.gameObject.SetActive(player.HasInteractable);
    }
}
