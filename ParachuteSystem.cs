
using UnityEngine;

public class ParachuteSystem : MonoBehaviour
{
    public GameObject parachuteObject;
    public float normalFallSpeed = 15f;
    public float parachuteFallSpeed = 3f;

    private bool parachuteOpened = false;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        if (parachuteObject != null)
            parachuteObject.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            OpenParachute();
        }

        if (rb != null && parachuteOpened)
        {
            Vector3 velocity = rb.linearVelocity;

            if (velocity.y < -parachuteFallSpeed)
            {
                velocity.y = -parachuteFallSpeed;
                rb.linearVelocity = velocity;
            }
        }
    }

    public void OpenParachute()
    {
        if (parachuteOpened)
            return;

        parachuteOpened = true;

        if (parachuteObject != null)
            parachuteObject.SetActive(true);

        Debug.Log("Parachute Opened!");
    }
}
