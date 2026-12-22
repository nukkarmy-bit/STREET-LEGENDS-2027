using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class FootballPlayerController : MonoBehaviour
{
    public bool isHuman;
    public float moveSpeed = 5.5f;
    public float sprintMultiplier = 1.45f;
    public float turnSpeed = 12f;
    public Vector2 moveInput;
    public bool sprintHeld;
    public Transform ball;

    private CharacterController controller;
    private Vector3 aiDirection;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (ball == null)
        {
            FootballBall found = FindObjectOfType<FootballBall>();
            if (found != null) ball = found.transform;
        }
    }

    void Update()
    {
        Vector3 direction;
        if (isHuman)
        {
            direction = new Vector3(moveInput.x, 0, moveInput.y);
            if (direction.sqrMagnitude > 1) direction.Normalize();
            direction = CameraRelative(direction);
        }
        else
        {
            direction = GetAIDirection();
        }

        float speed = moveSpeed * (sprintHeld ? sprintMultiplier : 1f);
        controller.SimpleMove(direction * speed);

        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion target = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, target,
                turnSpeed * Time.deltaTime);
        }
    }

    Vector3 CameraRelative(Vector3 input)
    {
        Camera cam = Camera.main;
        if (cam == null) return input;
        Vector3 forward = cam.transform.forward;
        Vector3 right = cam.transform.right;
        forward.y = 0; right.y = 0;
        return (forward.normalized * input.z + right.normalized * input.x).normalized;
    }

    Vector3 GetAIDirection()
    {
        if (ball == null) return Vector3.zero;
        Vector3 toBall = ball.position - transform.position;
        toBall.y = 0;
        float distance = toBall.magnitude;
        if (distance > 1.5f) return toBall.normalized;
        return transform.forward;
    }

    public void SetMoveInput(Vector2 value) => moveInput = Vector2.ClampMagnitude(value, 1f);
    public void SetSprint(bool value) => sprintHeld = value;
}
