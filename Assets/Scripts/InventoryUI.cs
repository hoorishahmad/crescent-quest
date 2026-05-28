using UnityEngine;
using TMPro;
public class InventoryUI : MonoBehaviour
{
    private TextMeshProUGUI chestText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        chestText = GetComponent<TextMeshProUGUI>();
    }
 
    public void UpdateChestText(PlayerInventory playerInventory)
    {
        chestText.text = playerInventory.NumberOfChests.ToString();
    }
}
