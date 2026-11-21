using UnityEngine;

public class PlayerWeapon : MonoBehaviour
{
    [Header("Weapon settings")] 
    [SerializeField] private Projectile prefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireRate;
    [SerializeField] private float fireRoation;
    [SerializeField] private float bulletCount;
    private float fireCounter;

    
    private void Update()
    {
        if (Input.GetButtonDown("Fire1") && Time.time >= fireCounter)
        {
            Shoot();
            fireCounter = Time.time + 1f /  fireRate;
        }
    }

    private void Shoot()
    {
        // calculate the angle of fire from here
        for (int i = 0; i < bulletCount; i++)
        {
            
            GameObject item = PoolManager.instance.getItemFromPool(
                "PlayerProjectile",
                firePoint.position,
                Quaternion.identity
            );
            Vector2 direction = FirePatterns.instance.SpreadPattern(i);
            print(direction);
            Projectile projectile = item.GetComponent<Projectile>();
            projectile.Initialise(direction);
        }

    }
}
