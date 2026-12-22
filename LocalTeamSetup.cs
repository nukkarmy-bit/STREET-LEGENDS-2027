using UnityEngine;

public class LocalTeamSetup : MonoBehaviour
{
    [Tooltip("Assign the three player objects for the home side.")]
    public GameObject[] homePlayers = new GameObject[3];

    [Tooltip("Assign the three player objects for the away side.")]
    public GameObject[] awayPlayers = new GameObject[3];

    public void EnableLocalPrototype()
    {
        SetTeam(homePlayers, true);
        SetTeam(awayPlayers, true);
    }

    private void SetTeam(GameObject[] team, bool active)
    {
        if (team == null) return;
        foreach (GameObject player in team)
            if (player != null) player.SetActive(active);
    }
}
