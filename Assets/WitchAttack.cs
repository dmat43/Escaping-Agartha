using UnityEngine;

public class WitchAttack : MonoBehaviour
{
    public GameObject swordPrefab; 
        public Transform spawnPoint;    
    public Transform player;       
    private float timer;

    void Start()
    {
        ResetTimer(); // Set first attack time
    }     

    void Update()
    {
        timer -= Time.deltaTime; 

        if (timer <= 0)
        {
            Attack();
            ResetTimer();
        }
    }

    void ResetTimer()
    {
    
        timer = Random.Range(3f, 5f);
    }

    void Attack()
    {
        // Spawn sword
        GameObject sword = Instantiate(swordPrefab, spawnPoint.position, Quaternion.identity);

        // Calculate direction to player
        Vector3 direction = (player.position - spawnPoint.position).normalized;

        // Launch sword forward
        Rigidbody rb = sword.GetComponent<Rigidbody>();
        rb.linearVelocity = direction * 15f; // Adjust speed as needed
    }
}