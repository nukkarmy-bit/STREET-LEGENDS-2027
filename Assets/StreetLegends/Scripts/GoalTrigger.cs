using UnityEngine;

public class GoalTrigger : MonoBehaviour
{
    public bool homeTeamScores;

    void OnTriggerEnter(Collider other)
    {
        FootballBall ball = other.GetComponent<FootballBall>();
        if (ball == null) return;
        MatchManager manager = FindObjectOfType<MatchManager>();
        if (manager != null) manager.Goal(homeTeamScores);
    }
}
