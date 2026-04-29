using UnityEngine;

public class ShootRaycast : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float weaponRange = 100f;
    [SerializeField] private float fireRate = 0.3f;
    [SerializeField] private int damage = 100;

    private float nextFireTime = 0f;

    void Update()
    {
        if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    private void Shoot()
    {
        Debug.Log("Disparo");

        RaycastHit hit;

        Debug.DrawRay(playerCamera.transform.position, playerCamera.transform.forward * weaponRange, Color.yellow, 1f);

        if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out hit, weaponRange))
        {
            Debug.Log("Hit: " + hit.collider.name);

            Health health = hit.collider.GetComponentInParent<Health>();
            if (health != null)
            {
                health.TakeDamage(damage);
            }
        }
    }
}