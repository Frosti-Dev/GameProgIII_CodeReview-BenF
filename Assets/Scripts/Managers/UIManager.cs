using System.Collections;
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject mainMenuUI;
    [SerializeField] private GameObject gameplayUI;
    [SerializeField] private GameObject pausedUI;
    [SerializeField] private GameObject optionsUI;
    [SerializeField] private GameObject gameEndUI;

    [Header("Interact Prompt")]
    [SerializeField] private TMP_Text promptText;
    [SerializeField] private string prompt;

    [Header("Interact Message")]
    [SerializeField] float messageDuration = 3.0f;
    [SerializeField] float fadeOutTime = 0.5f;

    [SerializeField] private TMP_Text messageText;
    private Coroutine messageFadeCoroutine;

    [Header("Dialogue")]
    // reference TMP IMage
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private float timeBetweenCharacters = 0.05f;
    private Coroutine typingCoroutine;

    [Header("Quest")]
    public int curQuest;
    [SerializeField] private TMP_Text mainQuestText;
    public TMP_Text mainQuestProgress;
    [SerializeField] private TMP_Text subQuestText;
    public TMP_Text subQuestProgress;


    [Header("Inventory")]
    public TMP_Text gemCountText;
    public TMP_Text flowerCountText;
    public TMP_Text fihCountText;
    public TMP_Text keyCountText;
    public TMP_Text rockCountText;
    

    private void Awake()
    {
        DisplayMessage("");
        HidePrompt();

        HideDialoguePanel();

        mainQuestText.text = "";
        mainQuestProgress.text = "";
        subQuestText.text = "";
        subQuestProgress.text = "";

    }

    public void HideAllUI()
    {
        gameplayUI.SetActive(false);
        mainMenuUI.SetActive(false);
        pausedUI.SetActive(false);
        optionsUI.SetActive(false);
        dialoguePanel.SetActive(false);
        gameEndUI.SetActive(false);

        HidePrompt();
        ClearMessage();
        HideDialoguePanel(); 

    }

    #region Menu UI
    public void ShowMainMenuUI()
    {
        HideAllUI();
        mainMenuUI.SetActive(true);
    }

    public void ShowGameplayUI()
    {
        HideAllUI();
        gameplayUI.SetActive(true);
    }
    public void ShowPausedUI()
    {
        optionsUI.SetActive(false);
        pausedUI.SetActive(true);
    }

    public void ShowOptionsUI()
    {
        pausedUI.SetActive(false);
        optionsUI.SetActive(true);
    }

    public void ShowGameEndUI()
    {
        HideAllUI();
        gameEndUI.SetActive(true);
    }

    #endregion

    #region Prompt

    public void ShowPrompt()
    {
        promptText.text = prompt;
        ClearMessage();
    }

    public void HidePrompt()
    {
        promptText.text = "";
    }

    #endregion

    #region Message

    public void DisplayMessage(string message)
    {

        // currentMessage = message;
        if (messageFadeCoroutine != null)
        {
            StopCoroutine(messageFadeCoroutine);
        }

        messageFadeCoroutine = StartCoroutine(DisplayMessageAndFade(message));
    }

    public void ClearMessage()
    {
        if (messageFadeCoroutine != null)
        {
            StopCoroutine(messageFadeCoroutine);
        }

        messageText.text = "";
    }

    private IEnumerator DisplayMessageAndFade(string message)
    {
        messageText.text = message;
        messageText.alpha = 1;

        float elapsedTime = 0f;

        yield return new WaitForSeconds(messageDuration); // Wait before fading out

        Color originalColor = messageText.color;

        while (elapsedTime < fadeOutTime) //changed from messageDuration (CODE REVIEW)
        {
            elapsedTime += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsedTime / fadeOutTime);

            messageText.alpha = alpha;

            yield return null;
        }
        messageText.text = "";
    }

    #endregion

    #region Dialogue

    public void ShowDialoguePanel()
    {
        dialoguePanel.SetActive(true);
    }

    public void HideDialoguePanel()
    {
        dialoguePanel.SetActive(false);
    }

    public void SetDialogueText(string dialogueString)
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }

        typingCoroutine = StartCoroutine(TypeText(dialogueString));
    }

    private IEnumerator TypeText(string textToType)
    {
        dialogueText.text = textToType;
        dialogueText.maxVisibleCharacters = 0;

        yield return null;

        int totalCharacters = textToType.Length;
        int visibleCount = 0;

        while (visibleCount <= totalCharacters)
        {
            dialogueText.maxVisibleCharacters = visibleCount;
            visibleCount++;

            yield return new WaitForSecondsRealtime(timeBetweenCharacters); //fixed from WaitforSeconds to WaitForSecondsRealtime (CODE REVIEW)
        }
    }

    #endregion

    #region Quests

    public void DisplayQuest(string questname, bool main, int numToComplete)
    {

        if (main)
        {
            mainQuestText.text = questname;
            DisplayQuestProgress(true, numToComplete);
        }

        else
        {
            subQuestText.text = questname;
            DisplayQuestProgress(false, numToComplete);
        }
    }

    public void DisplayQuestProgress(bool main, int numToComplete)
    {
        if (main)
        {
            mainQuestProgress.text = $"{gemCountText.text}/ {numToComplete}";
        }

        else 
        {
            if (curQuest == 1)
            {
                subQuestProgress.text = $"{flowerCountText.text}/ {numToComplete}";
            }

            else if (curQuest == 2)
            {
                subQuestProgress.text = $"{fihCountText.text}/ {numToComplete}";
            }

            else if (curQuest == 3)
            {
                subQuestProgress.text = $"{keyCountText.text}/ {numToComplete}";
            }

            else if (curQuest == 4)
            {
                subQuestProgress.text = $"{rockCountText.text}/ {numToComplete}";
            }
            else
            {
                subQuestProgress.text = "error";
            }
        }

    }

    public void ClearQuest(bool main)
    {
        if (main)
        {
            mainQuestText.text = "";
            mainQuestProgress.text = "";
        }

        else
        {
            subQuestText.text = "";
            subQuestProgress.text = "";
        }
    }
    #endregion
}
