using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;  
public class GameManager : MonoBehaviour
{
    private int score = 0;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private GameObject gameOverUi;
    [SerializeField] private GameObject gameWinUi;
    [SerializeField] private GameObject Heart;
    private bool isGameOver = false;
    private bool isGameWin = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateScore(); 
        gameOverUi.SetActive(false);
        gameWinUi.SetActive(false);
    }

    public void AddScore(int points)
    {
        if (!isGameOver && !isGameWin)
        {
            score += points;
            UpdateScore();
        }
    }

    private void UpdateScore() 
    {
        scoreText.text = score.ToString("Score: " + score);
    }
    public void GameOver()
    {
        if (isGameOver) return;
        isGameOver = true;
        score = 0;
        gameOverUi.SetActive(true);
        Time.timeScale = 0; // Pause the game
    }
    public void GameWin()
    {
        if (isGameWin) return;
        isGameWin = true;
        score = 0;
        gameWinUi.SetActive(true);
        Time.timeScale = 0; // Pause the game
    }
    public void RestartGame()
    {
        isGameOver = false;
        score = 0;
        UpdateScore();
        Time.timeScale = 1; // Resume the game
        SceneManager.LoadScene("Game");
    }
    public void GotoMenu()
    {
        SceneManager.LoadScene("Menu");
        Time.timeScale = 1; // Resume the game
    }
    public bool IsGameOver() { return isGameOver; } 
    public bool IsGameWin() { return isGameWin; }

}
