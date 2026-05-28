using UnityEngine;

public class Chest : MonoBehaviour
{
    private static bool firstChestMessageShown = false;

    private void OnTriggerEnter(Collider other)
    {
        PlayerInventory playerInventory = other.GetComponent<PlayerInventory>();
        if (playerInventory != null)
        {
            playerInventory.ChestCollected();
            AudioManager.Instance.PlayChestSound();

            // --- first chest message ---
            if (!firstChestMessageShown && StoryUI.Instance != null)
            {
                StoryUI.Instance.ShowMessage("First chest! Capsu is thriving.", 2.5f);
                firstChestMessageShown = true;
            }

            gameObject.SetActive(false);
        }
    }
}
