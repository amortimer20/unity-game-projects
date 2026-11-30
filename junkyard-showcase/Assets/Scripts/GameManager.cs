using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Keeps the score and the clock. Any script can reach it as GameManager.instance.
// Showcase version: the target is every crate in the level, and running out of balls ends the round.
public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public int score = 0;
    public int targetScore = 16;
    public float timeLeft = 40f;
    public float timeToTitle = 4f;
    public bool gameOver = false;
    public bool won = false;
    public string endMessage = "";
    public BallLauncher launcher;

    float stillTime = 0f;

    void Awake()
    {
        instance = this;
        Time.timeScale = 1f;
        Time.fixedDeltaTime = 0.02f;
    }

    void Start()
    {
        targetScore = FindObjectsByType<Crate>().Length;
    }

    void Update()
    {
        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            ResetScene();
        }

        if (gameOver == false)
        {
            timeLeft = timeLeft - Time.deltaTime;

            if (timeLeft <= 0f)
            {
                timeLeft = 0f;
                EndRound(false, "TIME'S UP");
            }
            else if (launcher != null && launcher.ballsLeft == 0)
            {
                // Out of balls: wait until the last shot has finished rolling.
                stillTime = BallsMoving() ? 0f : stillTime + Time.deltaTime;
                if (stillTime > 2f)
                {
                    EndRound(false, "OUT OF BALLS");
                }
            }
        }
        else
        {
            timeToTitle = timeToTitle - Time.unscaledDeltaTime;

            if (timeToTitle <= 0f)
            {
                SceneManager.LoadScene("Title");
            }
        }
    }

    bool BallsMoving()
    {
        foreach (Rigidbody2D body in FindObjectsByType<Rigidbody2D>())
        {
            if (body.gameObject.name.StartsWith("Ball") && body.position.y > -8f && body.linearVelocity.magnitude > 0.3f)
            {
                return true;
            }
        }
        return false;
    }

    void EndRound(bool playerWon, string message)
    {
        gameOver = true;
        won = playerWon;
        endMessage = message;
    }

    public void AddPoint()
    {
        if (gameOver == false)
        {
            score = score + 1;

            if (score >= targetScore)
            {
                EndRound(true, "YOU WIN!");
            }
        }
    }

    public void ResetScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
