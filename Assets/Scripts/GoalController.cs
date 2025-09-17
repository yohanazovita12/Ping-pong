using UnityEngine;

public class GoalController : MonoBehaviour
{
    [SerializeField] private bool isLeftGoal;   
    [SerializeField] private BallController bola;
    [SerializeField] private GameManager gameManager;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Bola"))
        {
            if (isLeftGoal)
            {                
                gameManager.Player2Scored();
            }
            else
            {
                gameManager.Player1Scored();
            }

            bola.LaunchBall();
        }
    }
}
