using UnityEngine;

public class DotProduct : MonoBehaviour
{
    public Transform player;
    public float fieldOfView = 45f;

    void Start()
    {
        
    }

    void Update()
    {
        CheckIfPlayerInFront();
        CheckFieldOfView();
    }

    void CheckIfPlayerInFront()
    {
        Vector3 toPlayer = (player.position - transform.position).normalized;
        float dot = Vector3.Dot(transform.forward, toPlayer);

        if (dot > 0)
        {
            Debug.Log("Player is Inside the Object");
        }
        else
        {
            Debug.Log("Player is Outside the Object");
        }
    }

    void CheckFieldOfView()
    {
        Vector3 toPlayer = (player.position - transform.position).normalized;
        float dot = Vector3.Dot(transform.forward, toPlayer);

        float threshold = Mathf.Cos(fieldOfView * Mathf.Deg2Rad);

        if (dot > threshold)
        {
            Debug.Log("Player is Inside the FOV");
        }

        else
        {
            Debug.Log("Player is Outside the FOV");
        }
    }

    public bool HitFromFront(Vector3 hitDirection)
    {
        hitDirection.Normalize();
        float dot = Vector3.Dot(transform.forward, hitDirection);
        return dot > 0;
    }

    void OnDrawGizmos()
    {
        if (player == null) return;

        Gizmos.color = Color.blue;
        Gizmos.DrawLine(transform.position, transform.position + transform.forward * 3);

        Gizmos.color = Color.green;
        Gizmos.DrawLine(transform.position, player.position);

        Gizmos.color = Color.yellow;
        Quaternion leftRot = Quaternion.Euler(0, -fieldOfView, 0);
        Quaternion rightRot = Quaternion.Euler(0, fieldOfView, 0);

        Gizmos.DrawLine(transform.position, transform.position + leftRot * transform.forward * 3);
        Gizmos.DrawLine(transform.position, transform.position + rightRot * transform.forward * 3);

    }
}
