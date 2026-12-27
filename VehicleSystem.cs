
using UnityEngine;

public class VehicleSystem : MonoBehaviour
{
    public float moveSpeed = 20f;
    public float turnSpeed = 80f;
    public float brakeSpeed = 10f;

    private float currentSpeed;

    void Update()
    {
        float vertical = Input.GetAxis("Vertical");
        float horizontal = Input.GetAxis("Horizontal");

        currentSpeed = vertical * moveSpeed;

        transform.Translate(
            Vector3.forward * currentSpeed * Time.deltaTime
        );

        if (Mathf.Abs(vertical) > 0.1f)
        {
            transform.Rotate(
                Vector3.up * horizontal *
                turnSpeed * Time.deltaTime
            );
        }

        if (Input.GetKey(KeyCode.Space))
        {
            currentSpeed = Mathf.MoveTowards(
                currentSpeed,
                0,
                brakeSpeed * Time.deltaTime
            );
        }
    }
}
