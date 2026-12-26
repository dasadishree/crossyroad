using UnityEngine;
using System.Collections.Generic;

public class HighScoreManager : MonoBehaviour
{
    public int maxScores = 5;
    private List<int> highScores = new List<int>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        LoadScores();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void LoadScores()
    {
        highScores.Clear();
        for(int i=0; i<maxScores; i++)
        {
            int score = PlayerPrefs.GetInt("HighScore"+i, 0);
            highScores.Add(score);
        }
        highScores.Sort((a, b) => b.CompareTo(a));
    }

    void SaveScores()
    {
        for(int i = 0; i<maxScores; i++)
        {  
            PlayerPrefs.SetInt("HighScore"+i, highScores[i]);
        }

    PlayerPrefs.Save();
    }

    public void AddScore(int newScore)
    {
        highScores.Add(newScore);
        highScores.Sort((a,b) => b.CompareTo(a));
        if(highScores.Count > maxScores)
        {
            highScores.RemoveAt(highScores.Count-1);
        }
        SaveScores();
    }

    public string GetHighScores()
    {
        string result = "HIGH SCORES\t";
        for(int i=0; i<highScores.Count; i++)
        {
            result+= "#"+(i + 1) + ". " + highScores[i] + "  ";
        }
        return result;
    }
}
