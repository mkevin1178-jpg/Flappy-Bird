using System.Collections.Generic;
using UnityEngine;

public class pipeCopy : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject pipe;

    [Tooltip("Horizontal distance in world units between consecutive pipe pairs.")]
    public float horizontalSpacing = 3.2f;

    [Tooltip("Spawn the first pipe immediately when spawning starts.")]
    public bool spawnOnStart = true;

    [Tooltip("Automatically spawn pipes at consistent horizontal spacing while playing.")]
    public bool autoSpawn = true;

    private readonly List<GameObject> spawnedPipes = new List<GameObject>();
    private Transform lastSpawnedPipe;
    private bool isSpawning;

    void Start()
    {
        if (GameManager.Instance == null && spawnOnStart)
        {
            StartSpawning();
        }
    }

    public void StartSpawning()
    {
        isSpawning = true;
        if (spawnOnStart && lastSpawnedPipe == null)
        {
            copy();
        }
    }

    public void StopSpawning()
    {
        isSpawning = false;
        StopAllCoroutines();
        CancelInvoke();
    }

    public void ResetSpawner()
    {
        StopSpawning();
        lastSpawnedPipe = null;

        for (int i = 0; i < spawnedPipes.Count; i++)
        {
            if (spawnedPipes[i] != null)
            {
                Destroy(spawnedPipes[i]);
            }
        }
        spawnedPipes.Clear();
    }

    public void copy()
    {
        if (pipe == null)
        {
            Debug.LogWarning("pipeCopy: Pipe prefab reference is not assigned.", this);
            return;
        }

        spawnedPipes.RemoveAll(p => p == null);
        GameObject spawned = Instantiate(pipe, transform.position, transform.rotation);
        spawnedPipes.Add(spawned);
        lastSpawnedPipe = spawned.transform;
    }

    void Update()
    {
        if (!autoSpawn || !isSpawning) return;

        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
        {
            return;
        }

        if (lastSpawnedPipe == null)
        {
            copy();
            return;
        }

        float spacing = Mathf.Max(0.5f, horizontalSpacing);
        float distanceMoved = transform.position.x - lastSpawnedPipe.position.x;
        if (distanceMoved >= spacing)
        {
            copy();
        }
    }
}