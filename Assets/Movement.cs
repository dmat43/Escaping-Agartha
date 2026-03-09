using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;

    private Rigidbody2D rb;
    private SpriteRenderer sr;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        float moveX = Input.GetAxisRaw("Horizontal");

        // Movement
        rb.linearVelocity = new Vector2(moveX * speed, rb.linearVelocity.y);

        // Flip based on direction
        if (moveX < 0)
        {
            sr.flipX = false; // facing right
        }
        else if (moveX > 0)
        {
            sr.flipX = true; // facing left
        }
    }
}