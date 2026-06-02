using System;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerMovementLeft : MonoBehaviour
{

    public GameObject player;
    public float speed = 12f;
    float boundary = 5f;
    float distance = 0;
    void Update() {
        distance = Time.deltaTime * speed;
        if (Input.GetKey(KeyCode.W) && player.transform.position.z < boundary) {
            player.transform.Translate(0, 0, distance);
            //player.transform.position.z += distance;
        }
        if (Input.GetKey(KeyCode.S) && player.transform.position.z > -boundary) {
            player.transform.Translate(0, 0, -distance);
            //player.transform.position.z -= distance;
        }

    }
}
