using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pipeCopy : MonoBehaviour
{
    public GameObject pipe;

    void Start()
    {

    }

    public void copy()
    {
        Instantiate(pipe, transform.position, transform.rotation);
    }

    void Update()
    {

    }
}