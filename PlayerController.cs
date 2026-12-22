using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float sprintMultiplier = 1.5f;
    public float rotationSpeed = 12f;
    public Transform cameraTransform;

    [Header("Mobile input")]
    public Vector2 moveInput;
    public bool sprintHeld;

    private CharacterController controller;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    void Update()
    {
        Vector3 input = new Vector3(moveInput.x, 0f, moveInput.y);
        if (input.sqrMagnitude < 0.001f) return;

        Vector3 forward = cameraTransform ? cameraTransform.forward : Vector3.forward;
        Vector3 right = cameraTransform ? cameraTransform.right : Vector3.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        Vector3 direction = (forward * input.z + right * input.x).normalized;
        float speed = moveSpeed * (sprintHeld ? sprintMultiplier : 1f);

        controller.SimpleMove(direction * speed);
        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion target = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, target, rotationSpeed * Time.deltaTime);
        }
    }

    // Connect these methods to on-screen joystick/button events.
    public void SetMoveInput(Vector2 value) => moveInput = Vector2.ClampMagnitude(value, 1f);
    public void SetSprint(bool value) => sprintHeld = value;
}
