using UnityEngine;
using UnityEngine.Events;
public class PlayerInventory : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public int NumberOfChests { get; private set; }

    public UnityEvent<PlayerInventory> OnChestCollected;

    public void ChestCollected()
    {
        NumberOfChests++;
        OnChestCollected.Invoke(this);
    }
}
