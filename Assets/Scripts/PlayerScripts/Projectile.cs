using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float damage;
    [SerializeField] private float lifetime;

    private Vector2 direction = Vector2.up;

    public void Initialise(Vector2 _direction)
    {
        direction = _direction.normalized;


        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(0, 0, angle - 90f);

    }
    private void Update()
    {
        transform.position += (Vector3)(direction * (speed * Time.deltaTime));
        lifetime -= Time.deltaTime;
        

        if (lifetime <= 0)
        {
            gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (gameObject.CompareTag("Enemy"))
        {
            if (other.CompareTag("Player"))
            {
                Player player = other.gameObject.GetComponent<Player>();
                player.takeDamage(damage);
                gameObject.SetActive(false);

            }
        }
        else
        {
            if (other.CompareTag("Enemy"))
            {
                Enemy enemy =
                    other.GetComponent<Enemy>();

                if (enemy != null)
                {
                    enemy.TakeDamage(1f);
                }

                gameObject.SetActive(false);
            }
            
        }

    }
}
