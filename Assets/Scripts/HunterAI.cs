using UnityEngine;

public class HunterAI : MonoBehaviour
{
    public Transform playerTransform;   // the player
    public float speed = 3f;            // move speed
    public float chaseRange = 15f;      // distance to start chasing

    private bool alertShown = false;    // to show message only once

    void Start()
    {
        // find the player by name (your Player object must be named "Player")
        playerTransform = GameObject.Find("Player").transform;
    }

    void Update()
    {
        if (playerTransform == null) return;

        // distance between hunter and player
        float distance = Vector3.Distance(transform.position, playerTransform.position);

        // if player is close enough -> chase
        if (distance < chaseRange)
        {
            // show the message ONCE
            if (!alertShown && StoryUI.Instance != null)
            {
                StoryUI.Instance.ShowMessage("Uh-oh... Blocko woke up. RUN!", 2.5f);
                alertShown = true;
            }

            // move towards player
            transform.position = Vector3.MoveTowards(
                transform.position,
                playerTransform.position,
                speed * Time.deltaTime
            );

            // optional: face the player
            transform.LookAt(playerTransform);
        }
    }
}
