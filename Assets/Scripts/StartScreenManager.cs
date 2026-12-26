using UnityEngine;

public class StartScreenManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlayGame()
    {
        Time.timeScale = 1f;
        gameObject.SetActive(false);
    }
}
