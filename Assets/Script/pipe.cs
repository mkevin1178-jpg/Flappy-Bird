using UnityEngine;

public class pipe : MonoBehaviour
{
    [Header("Movement")]
    [Tooltip("Horizontal speed in world units per second.")]
    public float kecepatan = 2.5f;

    [Header("Vertical Gap")]
    [Tooltip("Vertical opening between top and bottom pipes in world units.")]
    public float gapSize = 2.2f;

    [Tooltip("Minimum world Y center of the gap.")]
    public float minY = -1.4f;

    [Tooltip("Maximum world Y center of the gap.")]
    public float maxY = 2.8f;

    [Header("Child References (Optional)")]
    [SerializeField] private Transform topPipe;
    [SerializeField] private Transform bottomPipe;
    [SerializeField] private BoxCollider2D scoreTrigger;

    void Start()
    {
        EnsureChildReferences();
        ApplyGap();
        RandomizeVerticalPosition();
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
        {
            return;
        }

        transform.position += Vector3.left * kecepatan * Time.deltaTime;
    }

    private void EnsureChildReferences()
    {
        if (topPipe == null || bottomPipe == null)
        {
            SpriteRenderer[] renderers = GetComponentsInChildren<SpriteRenderer>();
            if (renderers.Length >= 2)
            {
                SpriteRenderer upper = renderers[0];
                SpriteRenderer lower = renderers[1];
                if (upper.transform.localPosition.y < lower.transform.localPosition.y)
                {
                    upper = renderers[1];
                    lower = renderers[0];
                }

                if (topPipe == null) topPipe = upper.transform;
                if (bottomPipe == null) bottomPipe = lower.transform;
            }
        }

        if (scoreTrigger == null)
        {
            foreach (BoxCollider2D col in GetComponentsInChildren<BoxCollider2D>())
            {
                if (col.isTrigger)
                {
                    scoreTrigger = col;
                    break;
                }
            }
        }
    }

    private void ApplyGap()
    {
        float scaleY = Mathf.Abs(transform.localScale.y);
        if (scaleY <= 0.0001f) scaleY = 1f;

        float safeGap = Mathf.Max(0.5f, gapSize);
        float localHalfGap = (safeGap * 0.5f) / scaleY;

        if (topPipe != null)
        {
            float topHalfHeight = GetSpriteLocalHalfHeight(topPipe);
            Vector3 pos = topPipe.localPosition;
            pos.y = topHalfHeight + localHalfGap;
            topPipe.localPosition = pos;
        }

        if (bottomPipe != null)
        {
            float bottomHalfHeight = GetSpriteLocalHalfHeight(bottomPipe);
            Vector3 pos = bottomPipe.localPosition;
            pos.y = -(bottomHalfHeight + localHalfGap);
            bottomPipe.localPosition = pos;
        }

        if (scoreTrigger != null)
        {
            Vector3 scorePos = scoreTrigger.transform.localPosition;
            scorePos.y = 0f;
            scoreTrigger.transform.localPosition = scorePos;
            scoreTrigger.size = new Vector2(scoreTrigger.size.x, safeGap / scaleY);
        }
    }

    private float GetSpriteLocalHalfHeight(Transform pipeChild)
    {
        SpriteRenderer sr = pipeChild.GetComponent<SpriteRenderer>();
        if (sr != null && sr.sprite != null)
        {
            return sr.sprite.bounds.extents.y;
        }
        return 1.6f;
    }

    private void RandomizeVerticalPosition()
    {
        float low = Mathf.Min(minY, maxY);
        float high = Mathf.Max(minY, maxY);
        float randomY = Random.Range(low, high);

        Vector3 pos = transform.position;
        pos.y = randomY;
        transform.position = pos;
    }
}