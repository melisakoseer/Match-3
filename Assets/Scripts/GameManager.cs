using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Keeps score, remaining moves and game state, and updates the UI.
public class GameManager : MonoBehaviour
{
    public int startMoves = 20;
    private int movesLeft;
    private int score;
    public bool isGameActive;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI movesText;
    public GameObject gameOverPanel;
    public SoundManager soundManager;
    public GameObject noMovesText;

    void Start()
    {
        isGameActive = true;
        score = 0;
        movesLeft = startMoves;
        UpdateUI();
    }

    public void AddScore(int points)
    {
        score += points;
        UpdateUI();
    }

    public void UseMove()
    {
        movesLeft--;
        UpdateUI();
    }

    public bool HasMovesLeft()
    {
        return movesLeft > 0;
    }

    public void GameOver()
    {
        isGameActive = false;
        gameOverPanel.SetActive(true);
        soundManager.PlayGameOver();
    }

    private void UpdateUI()
    {
        scoreText.text = "Score: " + score;
        movesText.text = "Moves: " + movesLeft;
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ShowNoMoves(bool show)
    {
        noMovesText.SetActive(show);
    }
}
