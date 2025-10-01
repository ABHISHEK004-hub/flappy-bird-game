using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Logicscript : MonoBehaviour
{
    public float playerScore;
    public Text ScoreText;
    public GameObject gameOverScreen;
    public GameObject mainMenuScreen;  
    public GameObject player;          

    [ContextMenu("Increase")]
    public void addScore(int scoreToAdd)
    {
        playerScore += scoreToAdd;
        ScoreText.text = playerScore.ToString();
    }

    public void restartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        Time.timeScale = 1f; 
    }

    public void gameOver()
    {
        gameOverScreen.SetActive(true);
        Time.timeScale = 0f;  
    }

    // ? Start the game when Play button is clicked
    public void gameStart()
    {
        mainMenuScreen.SetActive(false);  
        player.SetActive(true);           
        playerScore = 0;
        ScoreText.text = "0";

        Time.timeScale = 1f;  
        Debug.Log("Game Started!");
    }

    void Start()
    {
        
        Time.timeScale = 0f;

        
        if (player != null)
            player.SetActive(false);

        
        if (mainMenuScreen != null)
            mainMenuScreen.SetActive(true);
    }

    public void ReturnToMainMenu()
    {
        
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);

        
        Time.timeScale = 0f;
    }


    public void ExitGame()
    {
        Application.Quit();
        Debug.Log("Game Closed!"); 
    }


}
