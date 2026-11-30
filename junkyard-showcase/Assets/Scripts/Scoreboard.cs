using TMPro;
using UnityEngine;

// DLC: Scoreboard. Shows the goal, the balls and the clock on screen, and a banner when the round ends.
public class Scoreboard : MonoBehaviour
{
    public TextMeshProUGUI cratesText;
    public TextMeshProUGUI ballsText;
    public TextMeshProUGUI timeText;
    public GameObject banner;
    public TextMeshProUGUI bannerText;
    public TextMeshProUGUI bannerDetail;
    public BallLauncher launcher;

    void Update()
    {
        GameManager game = GameManager.instance;

        cratesText.text = "CRATES " + game.score + " / " + game.targetScore;
        ballsText.text = "BALLS " + launcher.ballsLeft;
        timeText.text = Mathf.CeilToInt(game.timeLeft).ToString();
        timeText.color = game.timeLeft < 6f ? new Color32(0xC0, 0x24, 0x1C, 0xFF) : new Color32(0x2A, 0x1A, 0x10, 0xFF);

        banner.SetActive(game.gameOver);
        if (game.gameOver)
        {
            bannerText.text = game.endMessage;
            bannerDetail.text = game.won
                ? "Every crate down with " + game.timeLeft.ToString("0.0") + " seconds left"
                : game.score + " of " + game.targetScore + " crates. Press R to try again";
        }
    }
}
