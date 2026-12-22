using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    public Transform target;
    public float smooth = 7f;
    public Vector3[] offsets =
    {
        new Vector3(0, 6, -8),
        new Vector3(0, 10, -4),
        new Vector3(0, 3.5f, -5)
    };
    private int mode;

    void LateUpdate()
    {
        if (target == null || offsets.Length == 0) return;
        Vector3 desired = target.position + target.rotation * offsets[mode];
        transform.position = Vector3.Lerp(transform.position, desired, smooth * Time.deltaTime);
        transform.LookAt(target.position + Vector3.up * 1.1f);
    }

    public void NextMode() { mode = (mode + 1) % offsets.Length; }
}
