using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogueManager : MonoBehaviour
{
    public Queue<string> dialogueQueue;

    private UIManager uiManager;
    private PlayerController playerController;
    private PlayerInteractionController playerInteractionController;

    public bool inDialogue = false;

    private void Awake()
    {
        uiManager = ServiceHub.Instance.UIManager;

        if (uiManager == null) Debug.LogError("UIManager not found in ServiceHub. Please ensure it is properly set up.");

        playerInteractionController = ServiceHub.Instance.PlayerController.GetComponent<PlayerInteractionController>();

        playerController = ServiceHub.Instance.PlayerController.GetComponent<PlayerController>();

        dialogueQueue = new Queue<string>();
    }

    public void StartDialogue(string[] sentences)
    {
        uiManager.ShowDialoguePanel();

        inDialogue = true;
        playerController.moveEnabled = false;

        foreach (string currentString in sentences)
        {
            dialogueQueue.Enqueue(currentString);
        }

        DisplayNextString();

    }

    public void DisplayNextString()
    {
        if(dialogueQueue.Count == 0)
        {
            EndDialogue();
            return;
        }

        else if (dialogueQueue.Count > 0)
        {
            uiManager.SetDialogueText(dialogueQueue.Dequeue());
        }
    }
    private void EndDialogue()
    {
        dialogueQueue.Clear();

        inDialogue = false;

        uiManager.HideDialoguePanel();

        playerController.moveEnabled = true;
    }
}
