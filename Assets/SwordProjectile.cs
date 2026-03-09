using UnityEngine;

public class SwordProjectile : MonoBehaviour
{
    public float lifeTime = 10f; 
    public int damage = 10;     // damage la jucator

    void Start()
    {
        Destroy(gameObject, lifeTime); // autodistrugere sabie
    }

    void Update() {
    transform.Rotate(0,0,500 * Time.deltaTime);
}
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Deal damage
            PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
            }
        }

        Destroy(gameObject); // distruge sabia
    }
}