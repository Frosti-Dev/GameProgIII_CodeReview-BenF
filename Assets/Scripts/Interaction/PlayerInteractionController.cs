using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractionController : MonoBehaviour
{
    public bool debugEnabled = false;
    private IInteractable targetInteractable;

    [SerializeField] private GameObject debugCurrentInteractable;

    private UIManager uiManager;

    private void Start()
    {
        uiManager = ServiceHub.Instance.UIManager;
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out IInteractable foundInteractable))
        {
            targetInteractable = foundInteractable;
            debugCurrentInteractable = other.gameObject;

            uiManager.ShowPrompt();

        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.TryGetComponent(out IInteractable foundInteractable))
        {
            targetInteractable = null;
            debugCurrentInteractable = null;

            uiManager.HidePrompt();
        }
    }


    // When Interact input pressed call this
    public void OnInteract(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            

            // if targetInteractable is not empty we can attempt to interact
            if (targetInteractable != null)
            {
                uiManager.HidePrompt();

                targetInteractable.Interact();
            }  
        }
    }


}
