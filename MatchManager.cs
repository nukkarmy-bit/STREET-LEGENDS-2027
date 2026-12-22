using UnityEngine;
using UnityEngine.UI;

public class MatchManager : MonoBehaviour
{
    public int homeScore;
    public int awayScore;
    public Text scoreText;
    public Transform ball;
    public Vector3 homeGoal;
    public Vector3 awayGoal;

    public void Goal(bool homeScored)
    {
        if (homeScored) homeScore++;
        else awayScore++;
        if (scoreText != null) scoreText.text = homeScore + " - " + awayScore;

        FootballBall football = ball != null ? ball.GetComponent<FootballBall>() : null;
        if (football != null) football.ResetBall(Vector3.up * 0.65f);
    }
}
