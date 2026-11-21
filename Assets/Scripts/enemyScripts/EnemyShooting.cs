using System;
using UnityEngine;

public class EnemyShooting : MonoBehaviour
{
    public  Transform firePoint;
    public int bulletCount;
    public float fireRate;
    public float currentFireRate;

    private void Start()
    {


    }

    private void Update()
    {
        currentFireRate -= Time.deltaTime;

        if (currentFireRate <= 0f)
        {
            Shoot();

            currentFireRate = fireRate;
        }


    }

    private void Shoot()
    {
        // calculate the angle of fire from here
        for (int i = 0; i < bulletCount; i++)
        {
            
            GameObject item = PoolManager.instance.getItemFromPool(
                "EnemyProjectile",
                firePoint.position,
                Quaternion.identity
            );
            Vector2 direction = FirePatterns.instance.BasicShotPattern(i);
            Projectile projectile = item.GetComponent<Projectile>();
            projectile.Initialise(direction);
        }

    }
}
