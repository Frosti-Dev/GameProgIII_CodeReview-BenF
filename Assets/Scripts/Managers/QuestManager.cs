using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class QuestManager : MonoBehaviour
{
    private DialogueManager dialogueManager;
    private UIManager uiManager;
    private Inventory inventory;
    private GameStateManager gameStateManager;

    public GameObject level5Trigger;

    public int activeSubQuest;

    [Header("QuestLine")]
    public bool mainQuestStarted = false;
    public bool mainQuestComplete = false;
    public GameObject gem1;
    [Space]
    public bool subQuest1Started = false;
    public bool subQuest1Complete = false;
    public GameObject gem2;
    [Space]
    public bool subQuest2Started = false;
    public bool subQuest2Complete = false;
    public GameObject gem3;
    [Space]
    public bool subQuest3Started = false;
    public bool subQuest3Complete = false;
    public GameObject gem4;
    [Space]
    public bool subQuest4Started = false;
    public bool subQuest4Complete = false;
    public GameObject gem5;



    private void Start()
    {
        dialogueManager = ServiceHub.Instance.DialogueManager;

        if (dialogueManager == null) Debug.LogError("DialogueManager not found in ServiceHub. Please ensure it is properly set up.");

        uiManager = ServiceHub.Instance.UIManager;

        if (uiManager == null) Debug.LogError("UIManager not found in ServiceHub. Please ensure it is properly set up.");

        gameStateManager = ServiceHub.Instance.GameStateManager;

        if (gameStateManager == null) Debug.LogError("GameStateManager not found in ServiceHub. Please ensure it is properly set up.");

        inventory = FindAnyObjectByType<Inventory>();
    }

    public void StartQuest(Quest quest)
    {
        activeSubQuest = quest._questID;
        uiManager.curQuest = activeSubQuest;

        uiManager.DisplayQuest(quest._name, quest._isMainQuest, quest._toComplete);

        if (quest._isMainQuest) mainQuestStarted = true;
        
        if (quest._questID == 1) subQuest1Started = true;

        if (quest._questID == 2) subQuest2Started = true;

        if (quest._questID == 3) subQuest3Started = true;

        if (quest._questID == 4) subQuest4Started = true;

        UpdateQuest();
        
    }
    private void Update()
    {
        if(mainQuestStarted) uiManager.DisplayQuestProgress( true, 5);

        if (subQuest1Started && !subQuest1Complete) uiManager.DisplayQuestProgress(false, 7);

        if (subQuest2Started && !subQuest2Complete) uiManager.DisplayQuestProgress(false, 5);

        if (subQuest3Started && !subQuest3Complete) uiManager.DisplayQuestProgress(false, 1);

    }

    public void UpdateQuest()
    {
     
        //main quest update
        uiManager.DisplayQuestProgress(true, 5);

        if (mainQuestStarted && inventory.GemCount == 0) gem1.SetActive(true);

        if (inventory.GemCount == 5)
        {
            mainQuestComplete = true;
        }

        //subquest 1 update
        if(subQuest1Started && !subQuest1Complete) uiManager.DisplayQuestProgress(false, 7);

        if (inventory.FlowerCount == 7)
        {
            subQuest1Complete = true;
        }

        if (subQuest1Complete && activeSubQuest == 0 && inventory.GemCount == 1) gem2.SetActive(true);

        //subquest 2 update
        if (subQuest2Started && !subQuest2Complete) uiManager.DisplayQuestProgress(false, 5);

        if (inventory.FihCount == 5)
        {
            subQuest2Complete = true;
        }

        if (subQuest2Complete && activeSubQuest == 0 && inventory.GemCount == 2) gem3.SetActive(true);


        //subquest 3 update
        if (subQuest3Started && !subQuest3Complete) uiManager.DisplayQuestProgress(false, 1);

        if (inventory.KeyCount == 1)
        {
            subQuest3Complete = true;
        }

        if (subQuest3Complete && activeSubQuest == 0 && inventory.GemCount == 3)
        {
            gem4.SetActive(true);
            level5Trigger.SetActive(true);
        }

        //subquest 4 update
        if (subQuest4Started && !subQuest4Complete) uiManager.DisplayQuestProgress(false, 3);

        if (inventory.RockCount == 3)
        {
            subQuest4Complete = true;
        }

        if (subQuest4Complete && activeSubQuest == 0 && inventory.GemCount == 4)
        {
            gem5.SetActive(true);
        }

        }

    public void EndQuest(Quest quest)
    {
        uiManager.ClearQuest(quest._isMainQuest);

        quest._complete = true;

        activeSubQuest = 0;

        UpdateQuest();

        if (quest._isMainQuest) mainQuestComplete = true;

        if (quest._questID == 1) subQuest1Complete = true;

        if (quest._questID == 2) subQuest2Complete = true;

        if (quest._questID == 3) subQuest3Complete = true;

        if (quest._questID == 4) subQuest4Complete = true;

    }

    public void EndGame()
    {
        gameStateManager.SetState(GameState.GameEnd);
    }
}
