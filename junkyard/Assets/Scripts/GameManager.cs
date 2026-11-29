using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Keeps the score and the clock. Any script can reach it as GameManager.instance.
public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public int score = 0;
    public int targetScore = 16;
    public float timeLeft = 20f;
    public float timeToTitle = 3f;
    public bool gameOver = false;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        Debug.Log("You have " + timeLeft + " seconds. Go!");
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
                gameOver = true;
                Debug.Log("Time's up! Score: " + score + ". Back to the title screen...");
            }
        }
        else
        {
            // The round is over: count down a second clock, then go back to the start screen.
            timeToTitle = timeToTitle - Time.deltaTime;

            if (timeToTitle <= 0f)
            {
                SceneManager.LoadScene("Title");
            }
        }
    }

    public void AddPoint()
    {
        if (gameOver == false)
        {
            score = score + 1;
            Debug.Log("Toppled! Score: " + score);

            if (score == targetScore)
            {
                gameOver = true;
                Debug.Log("You win with " + timeLeft.ToString("0.0") + " seconds left! Back to the title screen...");
            }
        }
    }

    public void ResetScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
