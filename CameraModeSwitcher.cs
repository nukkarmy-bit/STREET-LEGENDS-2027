using UnityEngine;

public class CameraModeSwitcher : MonoBehaviour
{
    public Transform target;
    public Vector3[] offsets =
    {
        new Vector3(0f, 5f, -7f),   // Follow
        new Vector3(0f, 10f, -3f),  // Tactical
        new Vector3(0f, 3f, -5f)    // Close
    };
    public float smooth = 6f;
    private int mode;

    void LateUpdate()
    {
        if (target == null || offsets.Length == 0) return;
        Vector3 desired = target.position + target.rotation * offsets[mode];
        transform.position = Vector3.Lerp(transform.position, desired, smooth * Time.deltaTime);
        transform.LookAt(target.position + Vector3.up * 1.2f);
    }

    public void NextCameraMode()
    {
        if (offsets.Length == 0) return;
        mode = (mode + 1) % offsets.Length;
    }
}
