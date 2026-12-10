using UnityEngine;

public class PlayerColorChanger : MonoBehaviour
{
    //Color switch
    private SpriteRenderer playerRenderer;

    private LevelManager levelManager;

    private void Start()
    {
        playerRenderer = GetComponent<SpriteRenderer>();

        levelManager = ServiceHub.Instance.LevelManager;
    }

    private void Update()
    {
        if (levelManager.currentActiveLevel ==  levelManager.level05)
        {
            ChangeColor(true);
        }
        else
        {
            ChangeColor(false);
        }
    }

    public void ChangeColor(bool active)
    {
        if (active)
        {
            playerRenderer.color = Color.black;
        }

        else
        {
            playerRenderer.color = Color.white;
        }
    }
}
