using UnityEngine;

public class Trampoline : MonoBehaviour
{
    [SerializeField] float force = 10f;

    [SerializeField] Transform anchor;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Rigidbody playerRb = collision.gameObject.GetComponent<Rigidbody>();

            if (playerRb != null)
            {
                playerRb.AddForce(Vector3.up * force, ForceMode.Impulse);
            }
        }

    }
}
