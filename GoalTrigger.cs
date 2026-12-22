using UnityEngine;

public class GoalTrigger : MonoBehaviour
{
    public MatchManager matchManager;
    public bool homeTeamScores;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Ball") || matchManager == null) return;
        if (homeTeamScores) matchManager.HomeGoal();
        else matchManager.AwayGoal();

        Rigidbody ballBody = other.attachedRigidbody;
        if (ballBody != null)
        {
            ballBody.velocity = Vector3.zero;
            ballBody.angularVelocity = Vector3.zero;
            ballBody.position = Vector3.zero; // Replace with a designated kickoff point.
        }
    }
}
