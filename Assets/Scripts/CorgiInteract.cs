using UnityEngine;

public class CorgiInteract : MonoBehaviour
{
    public Animator animator;

    private bool isPlayerNearby = false;
    private bool isHappy = false;

    void Start()
    {
        animator.SetBool("isPlayerNearby", false);
        animator.SetBool("isHappy", false);
    }

    void Update()
    {
        if (isPlayerNearby && Input.GetKeyDown(KeyCode.E))
        {
            if (!isHappy)
            {
                MakeHappy();
            }
        }
    }

    void MakeHappy()
    {
        isHappy = true;
        animator.SetBool("isHappy", true);

        Invoke(nameof(StopHappy), 3f);
    }

    void StopHappy()
    {
        isHappy = false;
        animator.SetBool("isHappy", false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNearby = true;
            animator.SetBool("isPlayerNearby", true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNearby = false;
            animator.SetBool("isPlayerNearby", false);
        }
    }

}
