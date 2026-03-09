using UnityEngine;

public class jump2 : MonoBehaviour
{
    public float fortaSaritura = 7f;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(Vector2.up * fortaSaritura, ForceMode2D.Impulse);
        }
    }
}
