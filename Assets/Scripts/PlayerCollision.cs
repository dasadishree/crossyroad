using UnityEngine;
using TMPro;

public class PlayerCollision : MonoBehaviour
{
    public GameObject gameOverPanel;
    public TMP_Text finalScoreText;
    public TMP_Text finalCoinText;
    public TMP_Text highScoreText;
    private bool hasDied = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Car"))
        {
            Debug.Log("player hit"+other.name);
            Die();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Die()
    {
        if (hasDied) return;
        FindFirstObjectByType<CameraFollow>().StopFollowing();
        hasDied = true;
        int score = FindFirstObjectByType<ScoreManager>().GetScore();
        FindFirstObjectByType<HighScoreManager>().AddScore(score);
        highScoreText.text = FindFirstObjectByType<HighScoreManager>().GetHighScores();
        GetComponent<PlayerMovement>().enabled = false;
        gameOverPanel.SetActive(true);
        finalScoreText.text = "Score: " + FindFirstObjectByType<ScoreManager>().GetScore();
        finalCoinText.text = "Coins: " + FindFirstObjectByType<CoinManager>().GetCoinCount();
    }

    public void RestartGame()
    {
        gameOverPanel.SetActive(false);
        hasDied = false;

        GetComponent<PlayerMovement>().enabled = true;
        GetComponent<PlayerMovement>().ResetPlayer();
        FindFirstObjectByType<ScoreManager>().ResetScore();
        FindFirstObjectByType<CameraFollow>().ResetCamera();
        FindFirstObjectByType<CoinManager>().ResetCoins();

        CoinCollect[] coins = FindObjectsByType<CoinCollect>(FindObjectsSortMode.None);
        foreach (CoinCollect coin in coins)
        {
            coin.Respawn();
        }
    }
}
