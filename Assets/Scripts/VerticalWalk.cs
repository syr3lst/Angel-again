using UnityEngine;

public class VerticalMovement : MonoBehaviour
{
    public float speed = 5f;

    private Rigidbody2D rb;
    private Animator anim;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        float moveY = Input.GetAxisRaw("Vertical");

        rb.velocity = new Vector2(rb.velocity.x, moveY * speed);

        bool isMoving = rb.velocity.sqrMagnitude > 0.01f;
        anim.SetBool("IsWalk", isMoving);
    }
}