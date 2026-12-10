using UnityEngine;

public class Interactable_Dialogue : MonoBehaviour, IInteractable
{
    public bool debugEnabled = false;
    public bool hasQuest;

    public int gnomeID;

    [SerializeField] private DialogueManager dialogueManager;
    [SerializeField] private QuestManager questManager;

    [SerializeField] private QuestGiver quest;
    [SerializeField] private bool isFinished = false;

    [Header("Dialogue Text")]
    [TextArea] public string[] sentences;
    [Space]
    [TextArea] public string[] busySentences;
    [Space]
    [TextArea] public string[] finishedSentences;


    private void Start()
    {
        dialogueManager = ServiceHub.Instance.DialogueManager;

        if (dialogueManager == null) Debug.LogError("DialogueManager not found in ServiceHub. Please ensure it is properly set up.");

        questManager = ServiceHub.Instance.QuestManager;

        if (questManager == null) Debug.LogError("QuestManager not found in ServiceHub. Please ensure it is properly set up.");

        quest = GetComponent<QuestGiver>();

        if (quest == null) hasQuest = false;

        else hasQuest = true;

    }


    public void Interact()
    {
        questManager.UpdateQuest();

        if (debugEnabled) Debug.Log($"Interacted with {gameObject.name}");

        if (gnomeID == 0)
        {

            if (!questManager.mainQuestStarted && !questManager.mainQuestComplete)
            {
                if (dialogueManager.inDialogue == true)
                {
                    dialogueManager.DisplayNextString();
                }

                else
                {
                    dialogueManager.StartDialogue(sentences);
                }
            }

            else if (questManager.mainQuestComplete)
            {
                quest.FinishQuest();
                isFinished = true;

                if (dialogueManager.inDialogue == true)
                {
                    dialogueManager.DisplayNextString();
                }

                else
                {
                    dialogueManager.StartDialogue(finishedSentences);
                }
            }

            else
            {
                
                if (dialogueManager.inDialogue == true)
                {
                    dialogueManager.DisplayNextString();
                }

                else
                {
                    dialogueManager.StartDialogue(busySentences);
                }
            }
        }

        else if (gnomeID == 1)
        {
            if (questManager.activeSubQuest == 0 && !isFinished)
            {
               

                if (dialogueManager.inDialogue == true)
                {
                    dialogueManager.DisplayNextString();
                }

                else
                {
                    dialogueManager.StartDialogue(sentences);
                }
            }

            else if (questManager.subQuest1Complete)
            {
                isFinished = true;
                
                if (dialogueManager.inDialogue == true)
                {
                    dialogueManager.DisplayNextString();
                }

                else
                {
                    dialogueManager.StartDialogue(finishedSentences);
                }
            }

            else
            {

                if (dialogueManager.inDialogue == true)
                {
                    dialogueManager.DisplayNextString();
                }

                else
                {
                    dialogueManager.StartDialogue(busySentences);
                }
            }
        }

        else if (gnomeID == 2)
        {
            if (questManager.activeSubQuest == 0 && !isFinished)
            {
                questManager.UpdateQuest();

                if (dialogueManager.inDialogue == true)
                {
                    dialogueManager.DisplayNextString();
                }

                else
                {
                    dialogueManager.StartDialogue(sentences);
                }
            }

            else if (questManager.subQuest2Complete)
            {
                isFinished = true;

                if (dialogueManager.inDialogue == true)
                {
                    dialogueManager.DisplayNextString();
                }

                else
                {
                    dialogueManager.StartDialogue(finishedSentences);
                }
            }

            else
            {

                if (dialogueManager.inDialogue == true)
                {
                    dialogueManager.DisplayNextString();
                }

                else
                {
                    dialogueManager.StartDialogue(busySentences);
                }
            }
        }

        else if (gnomeID == 3)
        {
            if (questManager.activeSubQuest == 0 && !isFinished)
            {
                questManager.UpdateQuest();

                if (dialogueManager.inDialogue == true)
                {
                    dialogueManager.DisplayNextString();
                }

                else
                {
                    dialogueManager.StartDialogue(sentences);
                }
            }

            else if (questManager.subQuest3Complete)
            {
           
                isFinished = true;

                if (dialogueManager.inDialogue == true)
                {
                    dialogueManager.DisplayNextString();
                }

                else
                {
                    dialogueManager.StartDialogue(finishedSentences);
                }
            }

            else
            {
                if (dialogueManager.inDialogue == true)
                {
                    dialogueManager.DisplayNextString();
                }

                else
                {
                    dialogueManager.StartDialogue(busySentences);
                }
            }
        }

        else
        {
            if (questManager.activeSubQuest == 0 && !isFinished)
            {

                questManager.UpdateQuest();

                if (dialogueManager.inDialogue == true)
                {
                    dialogueManager.DisplayNextString();
                }

                else
                {
                    dialogueManager.StartDialogue(sentences);
                }
            }

            else if (questManager.subQuest4Complete)
            {
                isFinished = true;

                if (dialogueManager.inDialogue == true)
                {
                    dialogueManager.DisplayNextString();
                }

                else
                {
                    dialogueManager.StartDialogue(finishedSentences);
                }
            }

            else
            {
                if (dialogueManager.inDialogue == true)
                {
                    dialogueManager.DisplayNextString();
                }

                else
                {
                    dialogueManager.StartDialogue(busySentences);
                }
            }
        }


        //quest
        if (dialogueManager.inDialogue == false)
        {
            if (questManager.activeSubQuest == 0 && !isFinished)
            {
                if (hasQuest) quest.GiveQuest();
            }

            //finish quest

            else if (questManager.activeSubQuest == 1 && questManager.subQuest1Complete && isFinished) quest.FinishQuest();

            else if (questManager.activeSubQuest == 2 && questManager.subQuest2Complete && isFinished) quest.FinishQuest();

            else if (questManager.activeSubQuest == 3 && questManager.subQuest3Complete && isFinished) quest.FinishQuest();

            else if (questManager.activeSubQuest == 4 && questManager.subQuest4Complete && isFinished) quest.FinishQuest();

            //end game?
            if (questManager.mainQuestComplete && isFinished)
            {
                questManager.EndGame();
            }

        }

    }
}
