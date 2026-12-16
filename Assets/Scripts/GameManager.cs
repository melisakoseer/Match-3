using UnityEngine;

public class GameManager : MonoBehaviour
{
    public int startMoves = 20;
    private int movesLeft;//kalan hamle
    private int score;
    public bool isGameActive;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Start()
    {
        isGameActive = true;
        score = 0;
        movesLeft = startMoves;
    }

    public void AddScore(int points)// skoru artýr
    {
        score += points;
        Debug.Log("Score: " + score);
    }

    public void UseMove()// bir hamle düþür
    {
        movesLeft--;
        Debug.Log("Kalan Hamle: " + movesLeft);
    }

    public bool HasMovesLeft()
    {
        return movesLeft > 0;
    }

    public void GameOver()
    {
        isGameActive = false;
        Debug.Log("Hamleniz bitti");
    }
}
