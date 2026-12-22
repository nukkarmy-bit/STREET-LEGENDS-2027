using UnityEngine;
using TMPro;

public class MatchManager : MonoBehaviour
{
    public int homeScore;
    public int awayScore;
    public TMP_Text scoreText;

    void Start() => RefreshScore();

    public void HomeGoal()
    {
        homeScore++;
        RefreshScore();
    }

    public void AwayGoal()
    {
        awayScore++;
        RefreshScore();
    }

    private void RefreshScore()
    {
        if (scoreText != null)
            scoreText.text = homeScore + "  -  " + awayScore;
    }
}
