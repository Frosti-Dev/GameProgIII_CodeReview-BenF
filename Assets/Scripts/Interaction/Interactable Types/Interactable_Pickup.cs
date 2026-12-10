using UnityEngine;

public class Interactable_Pickup : MonoBehaviour, IInteractable
{
    // Use this bool in the inspector to enable or disable debug messages in the console.
    public bool debugEnabled = false;

    [Header("What is this?")]
    public bool isGem;
    public bool isFlower;
    public bool isFih;
    public bool isKey;
    public bool isRock;

    [SerializeField] private Inventory inventory;

    [SerializeField] private QuestManager questManager;

    

    private void Start()
    {
        questManager = ServiceHub.Instance.QuestManager;

        inventory = FindAnyObjectByType<Inventory>();
    }


    public void Interact()
    {
        if (debugEnabled) Debug.Log("Interacted with " + gameObject.name);


        // add logic to add item to inventory
        if (isGem) inventory.AddItem(1);

        else if (isFlower)
        {
            questManager.UpdateQuest();
            inventory.AddItem(2);
        }
        else if (isFih)
        {
            questManager.UpdateQuest();
            inventory.AddItem(3);
        }

        else if(isKey)
        {
            questManager.UpdateQuest();
            inventory.AddItem(4);
        }

        else if (isRock)
        {
            questManager.UpdateQuest();
            inventory.AddItem(5);
        }
        questManager.UpdateQuest();

        gameObject.SetActive(false);

    }


    public void Focused()
    {
       
    }

    public void UnFocused()
    {
    }
}
