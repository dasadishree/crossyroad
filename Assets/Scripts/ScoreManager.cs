using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public Transform player;
    private int startingZ;
    private int score;
    public TMP_Text scoreText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startingZ = Mathf.FloorToInt(player.position.z);
    }

    // Update is called once per frame
    void Update()
    {
        int currentZ = Mathf.FloorToInt(player.position.z);
        score = Mathf.Max(score, currentZ - startingZ);
        scoreText.text = "Score: " + score;
    }

    public void ResetScore()
    {
        score = 0;
    }

    public int GetScore()
    {
        return score;
    }
}