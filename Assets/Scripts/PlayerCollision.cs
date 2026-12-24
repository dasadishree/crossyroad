using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Car"))
        {
            // Debug.Log("player hit car");
            Die();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Die()
    {
        GetComponent<PlayerMovement>().ResetPlayer();
        FindFirstObjectByType<ScoreManager>().ResetScore();
        FindFirstObjectByType<CameraFollow>().ResetCamera();
        FindFirstObjectByType<CoinManager>().ResetCoins();

        CoinCollect[] coins = FindObjectsByType<CoinCollect>(FindObjectsSortMode.None);
        foreach(CoinCollect coin in coins)
        {
            coin.Respawn();
        }
    }
}
