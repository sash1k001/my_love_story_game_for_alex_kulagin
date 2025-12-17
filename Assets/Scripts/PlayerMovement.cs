using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 3f;

    private Rigidbody2D rb;
    private Vector2 input;
    private Animator animator;
    private SpriteRenderer sr;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        input = new Vector2(x, y).normalized;

        if (animator != null)
            animator.SetFloat("Speed", input.magnitude);

        if (sr != null && Mathf.Abs(input.x) > 0.01f)
            sr.flipX = input.x < 0;
    }

    void FixedUpdate()
    {
        rb.linearVelocity = input * moveSpeed;
    }

}
