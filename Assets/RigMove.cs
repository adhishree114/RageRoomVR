using UnityEngine;

public class RigMove : MonoBehaviour
{
    public Transform head;
    public float speed = 1.5f;

    void Update()
    {
        Vector2 stick = OVRInput.Get(OVRInput.Axis2D.PrimaryThumbstick);
        Vector3 fwd = head.forward; fwd.y = 0; fwd.Normalize();
        Vector3 right = head.right; right.y = 0; right.Normalize();

        Vector3 p = transform.position + (fwd * stick.y + right * stick.x) * speed * Time.deltaTime;
        p.x = Mathf.Clamp(p.x, -2.6f, 2.6f);
        p.z = Mathf.Clamp(p.z, -2.6f, 2.6f);
        transform.position = p;
    }
}