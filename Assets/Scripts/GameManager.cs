using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("Mode Game")]
    [SerializeField] private bool singlePlayer = true;   

    [Header("UI Panels")]
    [SerializeField] private GameObject playerWinPanel;
    [SerializeField] private GameObject playerLosePanel;

    [Header("Score Settings")]
    [SerializeField] private int maxScore = 5;   

    private int player1Score = 0;
    private int player2Score = 0;

    [Header("UI Score Text")]
    [SerializeField] private Text player1ScoreText;
    [SerializeField] private Text player2ScoreText;

    void Start()
    {
        player1ScoreText.text = "0";
        player2ScoreText.text = "0";
    
        if (playerWinPanel) playerWinPanel.SetActive(false);
        if (playerLosePanel) playerLosePanel.SetActive(false);
    }

    public void Player1Scored()
    {
        if (player1Score >= maxScore || player2Score >= maxScore) return; 

        player1Score++;
        player1ScoreText.text = player1Score.ToString();
        Debug.Log("Player 1 score: " + player1Score);

        CheckWinCondition();
    }

    public void Player2Scored()
    {
        if (player1Score >= maxScore || player2Score >= maxScore) return; 

        player2Score++;
        player2ScoreText.text = player2Score.ToString();
        Debug.Log("Player 2 score: " + player2Score);

        CheckWinCondition();
    }

    void CheckWinCondition()
    {
        if (singlePlayer)
        {
            if (player1Score >= maxScore)
            {
                if (playerWinPanel) playerWinPanel.SetActive(true);
                Debug.Log("Player 1 WIN!");
                Time.timeScale = 0; 
            }
            else if (player2Score >= maxScore)
            {
                if (playerLosePanel) playerLosePanel.SetActive(true);
                Debug.Log("BOT WIN! Player Lose!");
                Time.timeScale = 0; 
            }
        }
        else
        {          
            if (player1Score >= maxScore)
            {
                if (playerWinPanel) playerWinPanel.SetActive(true);
                Debug.Log("Player 1 WIN!");
                Time.timeScale = 0;
            }
            else if (player2Score >= maxScore)
            {
                if (playerLosePanel) playerLosePanel.SetActive(true);
                Debug.Log("Player 2 WIN!");
                Time.timeScale = 0;
            }
        }
    }

    public void pindahScene(string tujuan)
    {
        Debug.Log("Button diklik! Mau pindah ke scene: " + tujuan);

        Time.timeScale = 1;
        SceneManager.LoadScene(tujuan);
    }

}
