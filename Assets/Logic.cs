using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class Logic : MonoBehaviour
{
    public Text scoreText;
    public GameObject gameOverScreen;
    public TMP_Text gameOverScreenText;
    public static bool isPaused;
    public GameObject pausemenu;
    public Text gameOverScore;

    private bool isGameOver;

    void Start()
    {
        Time.timeScale = 1f;
        isPaused = false;
        isGameOver = false;

        if (pausemenu != null)
        {
            pausemenu.SetActive(false);
        }
    }

    void Update()
    {
        // Do not allow the pause key to resume gameplay after a game over.
        if (isGameOver)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.P))
        {
            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    public void PauseGame()
    {
        if (isGameOver || isPaused)
        {
            return;
        }

        if (pausemenu != null)
        {
            pausemenu.SetActive(true);
        }

        Time.timeScale = 0f;
        isPaused = true;
    }

    public void ResumeGame()
    {
        if (isGameOver || !isPaused)
        {
            return;
        }

        if (pausemenu != null)
        {
            pausemenu.SetActive(false);
        }

        Time.timeScale = 1f;
        isPaused = false;
    }

    public void GameOver(string causeDeath)
    {
        // Collision and boundary checks can report the same game-over more than once.
        if (isGameOver)
        {
            return;
        }

        isGameOver = true;

        if (gameOverScreen != null)
        {
            gameOverScreen.SetActive(true);
        }

        if (gameOverScreenText != null)
        {
            switch (causeDeath)
            {
                case "tree":
                    gameOverScreenText.text = "Zort ağaç";
                    break;
                case "miniplane":
                    gameOverScreenText.text = "kamikaze";
                    break;
                default:
                    gameOverScreenText.text = "Game Over: Out of Bounds\nBetter Luck Next Time";
                    break;
            }
        }

        string currentScore = scoreText != null ? scoreText.text : "0";

        if (gameOverScore != null)
        {
            gameOverScore.text = "Your Score : " + currentScore;
        }

        if (scoreText != null)
        {
            scoreText.enabled = false;
        }

        if (pausemenu != null)
        {
            pausemenu.SetActive(false);
        }

        Time.timeScale = 0f;
        isPaused = true;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        isPaused = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        isPaused = false;
        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
