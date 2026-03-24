using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pipe : MonoBehaviour
{
    [SerializeField][Range(0,10)] float moveSpeed = 5;

    void Update() {
        transform.Translate(-moveSpeed*Time.deltaTime, 0, 0);
    }
}
