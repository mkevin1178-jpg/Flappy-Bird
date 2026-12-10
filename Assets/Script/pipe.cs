using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pipe : MonoBehaviour
{
    float Ypipe;
    public float kecepatan;

    void Start()
    {
        Ypipe = Random.Range(-1, 4);
    }

    void Update()
    {
        transform.localPosition = new Vector3(
            transform.localPosition.x - kecepatan,
            Ypipe,
            1f
        );
    }
}