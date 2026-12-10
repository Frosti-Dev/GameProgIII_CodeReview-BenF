using TMPro;
using UnityEngine;

public class QuestGiver : MonoBehaviour
{
    [SerializeField] QuestManager questManager;

    [Header("Which Quest")]
    public bool isMainQuest;
    public bool isSubQuest1;
    public bool isSubQuest2;
    public bool isSubQuest3;
    public bool isSubQuest4;


    [Header("Quest Info")]
    [TextArea] public string questName;
    [SerializeField] private int questID;
    [SerializeField] private int numToComplete;

    private Quest quest;

    private void Start()
    {
        questManager = ServiceHub.Instance.QuestManager;

        if (questManager == null) Debug.LogError("QuestManager not found in ServiceHub. Please ensure it is properly set up.");
    }

    public void GiveQuest()
    {
        if (isMainQuest) questID = 0;
        if (isSubQuest1) questID = 1;
        if (isSubQuest2) questID = 2;
        if (isSubQuest3) questID = 3;
        if (isSubQuest4) questID = 4;

        quest = new Quest(isMainQuest, questName, numToComplete, questID);
        questManager.StartQuest(quest);
    }

    public void FinishQuest()
    {
        questManager.EndQuest(quest);
    }
}
