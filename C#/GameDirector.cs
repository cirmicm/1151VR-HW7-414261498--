using TMPro;
using UnityEngine;

public class GameDirector : MonoBehaviour
{
    private const string HighScoreKey = "CoinCatcher_HighScore";

    [Header("Game Settings")]
    [SerializeField] private float totalTime = 60f;

    [Header("HUD UI (During Play)")]
    [SerializeField] private TMP_Text moneyText;
    [SerializeField] private TMP_Text timerText;

    [Header("Game Over UI")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private TMP_Text timeElapsedText;
    [SerializeField] private TMP_Text highScoreText;

    [Header("System References")]
    [SerializeField] private CoinFactory coinFactory;

    private int currentMoney = 0;
    private int highScore = 0;
    private float remainingTime;
    private bool isGameActive = true;

    private void Start()
    {
        remainingTime = totalTime;
        highScore = PlayerPrefs.GetInt(HighScoreKey, 0);

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        UpdateMoneyUI();
        UpdateTimerUI();
    }

    private void Update()
    {
        if (!isGameActive) return;

        remainingTime -= Time.deltaTime;
        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            UpdateTimerUI();
            EndGame();
            return;
        }

        UpdateTimerUI();
    }

    public void AddMoney(int amount)
    {
        if (!isGameActive) return;

        currentMoney += amount;
        UpdateMoneyUI();
    }

    private void UpdateMoneyUI()
    {
        if (moneyText != null)
        {
            moneyText.text = $"Money: {currentMoney}";
        }
    }

    private void UpdateTimerUI()
    {
        if (timerText != null)
        {
            timerText.text = $"Time: {Mathf.CeilToInt(remainingTime)}";
        }
    }

    private void EndGame()
    {
        isGameActive = false;

        if (coinFactory != null)
        {
            coinFactory.StopSpawning();
        }

        FallingCoin[] activeCoins = FindObjectsByType<FallingCoin>(FindObjectsSortMode.None);
        foreach (var coin in activeCoins)
        {
            coin.SetGameOver();
        }

        // Update and save high score
        if (currentMoney > highScore)
        {
            highScore = currentMoney;
            PlayerPrefs.SetInt(HighScoreKey, highScore);
            PlayerPrefs.Save();
        }

        // Populate Game Over screen texts
        if (finalScoreText != null)
        {
            finalScoreText.text = $"${currentMoney}";
        }

        if (timeElapsedText != null)
        {
            float elapsed = Mathf.Clamp(totalTime - remainingTime, 0f, totalTime);
            int elapsedSeconds = Mathf.FloorToInt(elapsed);
            int minutes = elapsedSeconds / 60;
            int seconds = elapsedSeconds % 60;
            timeElapsedText.text = $"{minutes:00}:{seconds:00}";
        }

        if (highScoreText != null)
        {
            highScoreText.text = $"${highScore}";
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }
}