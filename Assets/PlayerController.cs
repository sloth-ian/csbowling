using TMPro;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public AudioClip collisionSound;
    private AudioSource audioSource;

    public float moveSpeed = 10f;
    private Rigidbody rb;

    public TMP_Text scoreText;
    public TMP_Text winText;
    private int score;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();  
        rb = GetComponent<Rigidbody>();
        score = 0;
        scoreText.text = "Score: " + score;
        winText.text = "You Win!";
        winText.enabled = false;
    }

    void FixedUpdate()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 movement = new Vector3(moveX, 0, moveZ);
        rb.AddForce(movement * moveSpeed);
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Collectible"))
        {
            audioSource.PlayOneShot(collisionSound);
            Destroy(other.gameObject);
            score++;
        }
        if (score >= 5)
        {
            winText.enabled = true;
            Time.timeScale = 0f; // Pause game
        }
        scoreText.text = "Score: " + score;
    }
}
