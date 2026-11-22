using System;
using Unity.VisualScripting;
using UnityEngine;

public class FirePatterns : MonoBehaviour
{
    public static FirePatterns instance;

    private void Awake()
    {
        instance = this;
    }

    public Vector2 SpreadPattern(int bulletCount)
    {
        
        float original_angle = 135;
        
        // 0 = 135
        // 1 = 90
        // 2 = 45
        //135 
        float angleRad = (original_angle - (bulletCount*45)) * Mathf.Deg2Rad;
        return  new Vector2(
            Mathf.Cos(angleRad),
            Mathf.Sin(angleRad)
        );
    }

    public Vector2 BasicShotPattern(int bulletCount)
    {
        if (bulletCount > 1)
            return Vector2.zero;
        return Vector2.down;

    }

    public Vector2 AimAtPlayer(int bulletCount,Transform playerTransform, Transform myTransform)
    {
        Vector2 direction = (playerTransform.position - myTransform.position).normalized;

        return direction;
    }


}
