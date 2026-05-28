using UnityEngine;
using UnityEngine.UI;

public class Character_controller : MonoBehaviour
{
   //movement
    public float moveForce = 10f;
    public float rotateSpeed = 90f;
    public float jumpForce = 5f;

    //win or lose
    public int winTarget = 10;        // win when inventory reaches this
    public GameObject winPanel;       // "You Win" panel
    public GameObject gameOverPanel;  // "Game Over" panel

    private Rigidbody rb;
    private float v;
    private bool isGrounded = true;
    private bool isGameEnded = false;

    private PlayerInventory inventory;   // we read resource count from here

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotation;

        // get the inventory on the same player
        inventory = GetComponent<PlayerInventory>();

        Time.timeScale = 1f;

        if (winPanel != null) winPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
    }

    void Update()
    {
        if (isGameEnded) return;

        // movement input
        v = Input.GetAxis("Vertical");

        // rotation (A/D)
        float turnInput = 0f;
        if (Input.GetKey(KeyCode.A)) turnInput = -1f;
        else if (Input.GetKey(KeyCode.D)) turnInput = 1f;

        float turnAmount = turnInput * rotateSpeed * Time.deltaTime;
        transform.Rotate(0f, turnAmount, 0f);

        // jump
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            isGrounded = false;
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }

        // 🔹 WIN CHECK – use resource count from PlayerInventory
        if (!isGameEnded && inventory != null && inventory.NumberOfChests >= winTarget)
        {
            WinGame();
        }
    }

    void FixedUpdate()
    {
        if (isGameEnded) return;

        Vector3 force = transform.forward * v * moveForce;
        rb.AddForce(force, ForceMode.Force);
    }

    void OnCollisionEnter(Collision other)
    {
        // ground
        if (other.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }

        // enemy with normal collider
        if (!isGameEnded && other.gameObject.CompareTag("Enemy"))
        {
            GameOver();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (isGameEnded) return;

        // enemy with trigger collider
        if (other.CompareTag("Enemy"))
        {
            GameOver();
        }
    }

    void WinGame()
    {
        isGameEnded = true;
        Time.timeScale = 0f;
        Debug.Log("YOU WIN!");

        if (winPanel != null)
            winPanel.SetActive(true);
    }

    void GameOver()
    {
        isGameEnded = true;
        Time.timeScale = 0f;
        Debug.Log("GAME OVER!");

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
    }
}
