using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Score Settings")]
    public int requiredScore = 10;
    public int minimumFinishScore = 5;
    public TextMeshProUGUI scoreText;

    [Header("Health Settings")]
    public int playerHealth = 3;
    public TextMeshProUGUI healthText;

    [Header("Timer Settings")]
    public float gameTime = 90f;
    public TextMeshProUGUI timerText;

    [Header("Audio Settings")]
    public AudioSource audioSource;
    public AudioClip collectSound;
    public AudioClip hitSound;

    [Header("Player Reference")]
    public PlayerController playerController;

    private int currentScore = 0;
    private bool gameEnded = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        UpdateScoreUI();
        UpdateHealthUI();
        UpdateTimerUI();
        UpdatePlayerSpeed();
    }

    void Update()
    {
        if (gameEnded == true)
        {
            return;
        }

        gameTime -= Time.deltaTime;

        if (gameTime <= 0)
        {
            gameTime = 0;
            UpdateTimerUI();
            GameOver();
            return;
        }

        UpdateTimerUI();
    }

    public void AddScore(int amount)
    {
        if (gameEnded == true)
        {
            return;
        }

        currentScore += amount;

        if (audioSource != null && collectSound != null)
        {
            audioSource.PlayOneShot(collectSound);
        }

        UpdateScoreUI();
        UpdatePlayerSpeed();

        // Instant win when score becomes 10/10
        if (currentScore >= requiredScore)
        {
            WinGame();
        }
    }

    public void TakeDamage(int damage)
    {
        if (gameEnded == true)
        {
            return;
        }

        playerHealth -= damage;

        if (audioSource != null && hitSound != null)
        {
            audioSource.PlayOneShot(hitSound);
        }

        if (playerHealth <= 0)
        {
            playerHealth = 0;
            UpdateHealthUI();
            GameOver();
            return;
        }

        UpdateHealthUI();
    }

    public void ReachFinishLine()
    {
        if (gameEnded == true)
        {
            return;
        }

        // Finish line win only if score is 5 or more
        if (currentScore >= minimumFinishScore)
        {
            WinGame();
        }
        else
        {
            GameOver();
        }
    }

    void UpdatePlayerSpeed()
    {
        if (playerController == null)
        {
            return;
        }

        if (currentScore <= 2)
        {
            playerController.forwardSpeed = 10f;
        }
        else if (currentScore <= 5)
        {
            playerController.forwardSpeed = 15f;
        }
        else if (currentScore <= 8)
        {
            playerController.forwardSpeed = 20f;
        }
        else
        {
            playerController.forwardSpeed = 26f;
        }
    }

    void WinGame()
    {
        gameEnded = true;
        SceneManager.LoadScene("WinScene");
    }

    void GameOver()
    {
        gameEnded = true;
        SceneManager.LoadScene("GameOverScene");
    }

    void UpdateScoreUI()
    {
        scoreText.text = "Rickshaw Parts: " + currentScore + "/" + requiredScore;
    }

    void UpdateHealthUI()
    {
        healthText.text = "Health: " + playerHealth;
    }

    void UpdateTimerUI()
    {
        timerText.text = "Time: " + Mathf.CeilToInt(gameTime);
    }
}