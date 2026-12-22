using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BallController : MonoBehaviour
{
    public float kickForce = 7f;
    public float passForce = 4f;
    public float maxSpeed = 18f;

    private Rigidbody body;

    void Awake() => body = GetComponent<Rigidbody>();

    void FixedUpdate()
    {
        if (body.velocity.magnitude > maxSpeed)
            body.velocity = body.velocity.normalized * maxSpeed;
    }

    public void Shoot(Transform player)
    {
        Kick(player, kickForce);
    }

    public void Pass(Transform player)
    {
        Kick(player, passForce);
    }

    private void Kick(Transform player, float force)
    {
        if (player == null) return;
        Vector3 direction = player.forward + Vector3.up * 0.08f;
        body.AddForce(direction.normalized * force, ForceMode.Impulse);
    }
}
