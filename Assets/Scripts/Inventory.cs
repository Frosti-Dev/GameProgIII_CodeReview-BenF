using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    private UIManager uiManager;

    public int GemCount = 0;
    public int FlowerCount = 0;
    public int FihCount = 0;
    public int KeyCount = 0;
    public int RockCount = 0;

    void Start()
    {
        uiManager = ServiceHub.Instance.UIManager;

        if (uiManager == null) Debug.LogError("UIManager not found in ServiceHub. Please ensure it is properly set up.");
    }

    private void UpdateUI()
    {
        uiManager.gemCountText.text = GemCount.ToString();
        uiManager.flowerCountText.text = FlowerCount.ToString();
        uiManager.fihCountText.text = FihCount.ToString();
        uiManager.keyCountText.text = KeyCount.ToString();
        uiManager.rockCountText.text = RockCount.ToString();
    }

    public void AddItem(int item)
    {
        if (item == 1) GemCount++;
        if (item == 2) FlowerCount++;
        if (item == 3) FihCount++;
        if (item == 4) KeyCount++;
        if (item == 5) RockCount++;

        UpdateUI();
    }

    public void RemoveItem(int item)
    {
        if (item == 1) GemCount--;
        if (item == 2) FlowerCount--;
        if (item == 3) FihCount--;
        if (item == 4) KeyCount--;
        if (item == 5) RockCount--;

        UpdateUI();
    }
}
