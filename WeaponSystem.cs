
using UnityEngine;

public class WeaponSystem : MonoBehaviour
{
    public float damage = 25f;
    public float range = 100f;
    public float fireRate = 0.2f;

    private float nextFireTime;

    public Camera playerCamera;

    void Update()
    {
        if (Input.GetButton("Fire1") &&
            Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void Shoot()
    {
        RaycastHit hit;

        if (Physics.Raycast(
            playerCamera.transform.position,
            playerCamera.transform.forward,
            out hit,
            range))
        {
            PlayerHealth enemy =
                hit.transform.GetComponent<PlayerHealth>();

            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }

            Debug.Log("Shot: " + hit.transform.name);
        }
    }
}
