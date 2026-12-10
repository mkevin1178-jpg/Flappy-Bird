using UnityEngine;

public class destroyPipe : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        pipe pipeRoot = other.GetComponentInParent<pipe>();
        if (pipeRoot != null)
        {
            Destroy(pipeRoot.gameObject);
        }
    }
}