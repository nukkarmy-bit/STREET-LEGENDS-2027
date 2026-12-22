using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class FootballBall : MonoBehaviour
{
    public float shootForce = 10f;
    public float passForce = 6f;
    public float maxSpeed = 20f;
    private Rigidbody body;

    void Awake() { body = GetComponent<Rigidbody>(); }

    void FixedUpdate()
    {
        if (body.velocity.magnitude > maxSpeed)
            body.velocity = body.velocity.normalized * maxSpeed;
    }

    public void Shoot(Transform player) { Kick(player, shootForce); }
    public void Pass(Transform player) { Kick(player, passForce); }

    private void Kick(Transform player, float force)
    {
        if (player == null) return;
        Vector3 direction = player.forward + Vector3.up * 0.08f;
        body.AddForce(direction.normalized * force, ForceMode.Impulse);
    }

    public void ResetBall(Vector3 position)
    {
        body.velocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        body.position = position;
    }
}
