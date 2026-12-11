using UnityEngine;


public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smooth = 5f;
    public Vector2 offset = new Vector2(2f, 1f);
    public float minY = 0f;

    void LateUpdate()
    {
        if (target == null) return;
        Vector3 goal = new Vector3(target.position.x + offset.x,
                                   Mathf.Max(target.position.y + offset.y, minY),
                                   transform.position.z);
        transform.position = Vector3.Lerp(transform.position, goal, smooth * Time.deltaTime);
    }
}
