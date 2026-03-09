using UnityEngine;

public class GlowySword : MonoBehaviour
{
    public float speed = 15f;          // Sword flying speed
    public float lifetime = 5f;        // Sword auto-destroy time
    public int damage = 20;            // Damage to player

    public Transform target;           // Player target
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        if(target != null)
        {
            // Launch toward target
            Vector3 direction = (target.position - transform.position).normalized;
            rb.linearVelocity = direction * speed;
        }

        // Destroy sword auto after lifetime
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
      
    }

    void OnCollisionEnter(Collision collision)
    {
        // Damage player if hit
        if(collision.gameObject.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
            if(playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
            }
        }

        // Destroy sword on any collision
        Destroy(gameObject);
    }
}