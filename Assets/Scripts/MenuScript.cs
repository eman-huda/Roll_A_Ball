
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;


public class MenuScript : MonoBehaviour
{
    
    public TMP_Text highscoreText;
    public void switchScene(int sceneNo)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneNo);
    }
    void Start()
    {
        // just read the saved high score and display it
        
        int highestScore = PlayerPrefs.GetInt("Highest Score");
        Debug.Log("Highest score", highestScore);
        if (highscoreText!=null)
        highscoreText.text = "HIGHEST SCORE: " + highestScore;
    }
    


}
