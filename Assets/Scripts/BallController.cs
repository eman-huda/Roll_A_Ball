using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class BallController : MonoBehaviour
{
    [Header("Movement")]
    public Rigidbody rigidBody;
    public float speed = 10f;
    public float jumpSpeed = 10f;
    public bool isGrounded = true;

    [Header("Score")]
    public int score = 0;
    public TMP_Text scoreText;

    [Header("UI & Sounds")]
    public GameObject panel;          // Level complete
    public GameObject gameOverPanel;  // Game Over
    public AudioSource audioSource;
    public AudioClip coinSound;
    public AudioClip gemSound;
    public AudioClip fruitSound;
    public AudioClip gameOverSound;
    public AudioClip gameWinSound;

   

    void Update()
    {
        
        Vector3 movement = Vector3.zero;

        // --- Mobile tilt 
#if UNITY_ANDROID || UNITY_IOS
        Vector3 tilt = Input.acceleration*12f;
        movement = new Vector3(tilt.x, 0f, tilt.y);
#endif

        // --- Keyboard 
#if UNITY_EDITOR
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");
        movement = new Vector3(moveX, 0f, moveZ);
#endif

        rigidBody.AddForce(movement * speed);

        // ----- Jump -----
        bool jumpInput = false;

        // Mobile touch
        if ((Input.touchCount > 0) && isGrounded)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
                jumpInput = true;
        }

        // Keyboard jump
#if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
            jumpInput = true;
#endif

        if (jumpInput)
            Jump();

       
    }

    void Jump()
    {
        isGrounded = false;
        float horizontalSpeed = new Vector3(rigidBody.velocity.x, 0, rigidBody.velocity.z).magnitude;
        float jumpForce = jumpSpeed + horizontalSpeed * 0.5f;
        rigidBody.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
            isGrounded = true;

        if (collision.gameObject.CompareTag("Obstacle"))
            GameOver();

        if (collision.gameObject.CompareTag("Flag"))
        {
            SaveHighScore();
            Time.timeScale = 0f;
            audioSource.PlayOneShot(gameWinSound);
            panel.SetActive(true);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Collectables"))
        {
            score++;
            audioSource.PlayOneShot(coinSound);
            other.gameObject.SetActive(false);
        }
        else if (other.CompareTag("GemCollectable"))
        {
            score += 10;
            audioSource.PlayOneShot(gemSound);
            other.gameObject.SetActive(false);
        }
        else if (other.CompareTag("FruitCollectable"))
        {
            score += 5;
            audioSource.PlayOneShot(fruitSound);
            other.gameObject.SetActive(false);
        }

        scoreText.text = "Score: " + score;
    }

    public void SaveHighScore()
    {
        int highestScore = PlayerPrefs.GetInt("Highest Score", 0);
        if (score > highestScore)
        {
            PlayerPrefs.SetInt("Highest Score", score);
            PlayerPrefs.Save();
        }
    }

    void GameOver()
    {
        SaveHighScore();
        Time.timeScale = 0f;
        audioSource.PlayOneShot(gameOverSound);
        gameOverPanel.SetActive(true);
    }
}
