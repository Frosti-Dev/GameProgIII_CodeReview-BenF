using UnityEngine;

public class ServiceHub : MonoBehaviour
{
    public static ServiceHub Instance { get; private set; }

    [Header("Manager References")]
    [SerializeField] private PlayerController playerController;
    [SerializeField] private LevelManager levelManager;
    [SerializeField] private GameStateManager gameStateManager;
    [SerializeField] private UIManager uiManager;
    [SerializeField] private DialogueManager dialogueManager;
    [SerializeField] private QuestManager questManager;


    // public accessors for each system to allow other scripts to easily access them

    public PlayerController PlayerController => playerController;
    public UIManager UIManager => uiManager;
    public DialogueManager DialogueManager => dialogueManager;
    public GameStateManager GameStateManager => gameStateManager;
    public LevelManager LevelManager => levelManager;
    public QuestManager QuestManager => questManager;


    private void Awake()
    {
        #region Singleton Pattern

        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }

        #endregion
    }
}
