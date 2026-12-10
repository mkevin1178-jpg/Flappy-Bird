using UnityEngine;

public class birdCollision : MonoBehaviour
{
    [SerializeField] private float maxCeilingY = 4.75f;

    private Rigidbody2D rb;
    private Animator anim;
    private Vector3 initialPosition;
    private Quaternion initialRotation;
    private float initialGravityScale;
    private bool isDead;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        initialPosition = transform.position;
        initialRotation = transform.rotation;
        if (rb != null)
        {
            initialGravityScale = rb.gravityScale;
        }
    }

    void Update()
    {
        if (isDead || GameManager.Instance == null || GameManager.Instance.CurrentState != GameState.Playing)
        {
            return;
        }

        if (transform.position.y > maxCeilingY)
        {
            Vector3 pos = transform.position;
            pos.y = maxCeilingY;
            transform.position = pos;

            if (rb != null && rb.linearVelocity.y > 0f)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            }
        }
    }

    public void ResetBird()
    {
        isDead = false;
        transform.position = initialPosition;
        transform.rotation = initialRotation;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.gravityScale = initialGravityScale;
        }

        if (anim != null)
        {
            anim.speed = 1f;
        }
    }

    public void StopBird()
    {
        isDead = true;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.gravityScale = 0f;
        }

        if (anim != null)
        {
            anim.speed = 0f;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead || GameManager.Instance == null || GameManager.Instance.CurrentState != GameState.Playing)
        {
            return;
        }

        if (collision.collider.GetComponentInParent<pipe>() != null)
        {
            GameManager.Instance.TriggerGameOver();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (isDead || GameManager.Instance == null || GameManager.Instance.CurrentState != GameState.Playing)
        {
            return;
        }

        if (other.CompareTag("grd"))
        {
            GameManager.Instance.TriggerGameOver();
            return;
        }

        if (other.gameObject.name == "addScore")
        {
            other.enabled = false;
            GameManager.Instance.AddScore(1);
        }
    }
}
