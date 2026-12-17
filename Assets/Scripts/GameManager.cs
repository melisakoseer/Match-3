using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public int startMoves = 20;
    private int movesLeft;//kalan hamle
    private int score;
    public bool isGameActive;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI movesText;
    public GameObject gameOverPanel;
    public SoundManager soundManager;
    public GameObject noMovesText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Start()
    {
        isGameActive = true;
        score = 0;
        movesLeft = startMoves;
        UpdateUI();
    }

    public void AddScore(int points)// skoru artýr
    {
        score += points;
        UpdateUI();//skor degisti ekrani guncelle
        Debug.Log("Score: " + score);
    }

    public void UseMove()// bir hamle düþür
    {
        movesLeft--;
        UpdateUI();//hamle degisti ekrani guncelle
        Debug.Log("Kalan Hamle: " + movesLeft);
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
        scoreText.text = "Score: "+ score;
        movesText.text ="Moves: "+movesLeft;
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
