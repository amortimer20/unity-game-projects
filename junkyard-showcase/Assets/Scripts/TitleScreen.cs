using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// The start screen. Nothing happens until the player is ready: Space loads the game.
public class TitleScreen : MonoBehaviour
{
    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene("Junkyard");
        }
    }
}
