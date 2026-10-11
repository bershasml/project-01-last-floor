using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class ComputerUI : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private GameObject computerUI;
    [SerializeField] private GameObject terminal;
    [SerializeField] private ObjectiveManager objectiveManager;
    [SerializeField] private GameObject paper;
    [SerializeField] private AudioSource printerAudio;
    [SerializeField] private TMP_Text terminalText;
    [SerializeField] private GameObject archiveInteraction;
    [SerializeField] private GameObject completeReportButton;

    private bool isPrinted = false;
    private bool reportDelivered = false;
    private bool archiveTaskStarted = false;
    private void Start()
    {
        computerUI.SetActive(false);
        terminal.SetActive(false);
    }

    private void Update()
    {
        if(computerUI.activeSelf && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Close();
        }
    }

    public void Open()
    {
        terminal.SetActive(false);  
        computerUI.SetActive(true);
        player.SetControlEnabled(false);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

    }

    public void Close()
    {
        computerUI.SetActive(false);
        player.SetControlEnabled(true);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void OpenWork()
    {
        terminal.SetActive(true);
        if (reportDelivered && !archiveTaskStarted)
        {
            archiveTaskStarted = true;
            terminalText.text =
                "OFFICE WORK SYSTEM v2.4\n\n" +
                "ERROR: Missing data in the next report.\n\n" +
                "Required files are stored in the archive.\n" +
                "Location: Filing cabinet.";
            completeReportButton.SetActive(false);
            archiveInteraction.SetActive(true);
            objectiveManager.SetObjective("Find the archived data");
        }
    }

    public void CloseWork()
    {
        terminal.SetActive(false);
    }

    public void CompleteReport()
    {
        if(isPrinted)
        {
            return;
        }
        isPrinted = true;
        paper.SetActive(true);
        printerAudio.Play();
        objectiveManager.CompleteObjective("Pick up printed report");
    }

    public void OnReportDelivered()
    {
        reportDelivered = true;
    }
}
