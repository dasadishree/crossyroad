using UnityEngine;
using TMPro;

public class CoinManager : MonoBehaviour
{
    public TMP_Text coinText;

    private int coinCount = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void CollectCoin()
    {
        coinCount++;
        coinText.text = "Coins: " + coinCount;
        Debug.Log("Coins:" + coinCount);
    }

    public void ResetCoins()
    {
        coinCount = 0;
        coinText.text = "Coins: " + coinCount;
    }
    public int GetCoinCount()
    {
        return coinCount;
    }
}
