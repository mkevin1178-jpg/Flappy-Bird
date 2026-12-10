using UnityEngine;
using UnityEngine.EventSystems;

public class control : MonoBehaviour
{
    public float berat, tinggiLoncat;
    public GameObject bird;

    private Rigidbody2D birdRb;

    void Start()
    {
        if (bird != null)
        {
            birdRb = bird.GetComponent<Rigidbody2D>();
        }
    }

    void OnMouseDown()
    {
        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
        {
            return;
        }

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        if (birdRb == null && bird != null)
        {
            birdRb = bird.GetComponent<Rigidbody2D>();
        }

        if (birdRb == null) return;

        birdRb.gravityScale = berat;
        birdRb.linearVelocity = new Vector2(birdRb.linearVelocity.x, tinggiLoncat);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.PlayFlapSfx();
        }
    }
}