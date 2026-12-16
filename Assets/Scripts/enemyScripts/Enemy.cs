using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] public float health;
    [SerializeField] public float speed;

    private Rigidbody2D rb;


    private void Awake()
    {
        rb=GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;
    }

    private void FixedUpdate()
    {
        /*Vector2 movement = Vector2.down * speed;
        
        rb.MovePosition(
            rb.position + movement * Time.fixedDeltaTime);
        */
    }

    public void TakeDamage(float damage)
    {
        health -= damage;

        if (health <= 0)
        {
            Destroy(gameObject);
        }     
    }
}
