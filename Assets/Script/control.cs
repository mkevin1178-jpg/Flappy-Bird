using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class control : MonoBehaviour {
    public float berat, tinggiLoncat;
    public GameObject bird;

    // Use this for initialization
    void Start () {

    }

    void OnMouseDown(){
        bird.GetComponent<Rigidbody2D>().gravityScale = berat;
        bird.GetComponent<Rigidbody2D>().linearVelocity = new Vector2 (bird.GetComponent<Rigidbody2D>().linearVelocity.x, tinggiLoncat);
    }

    // Update is called once per frame
    void Update () {

    }
}