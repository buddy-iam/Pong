using Unity.VisualScripting;
using UnityEngine;

public class PlayerMovementRight : MonoBehaviour
{

    public GameObject player;
    public float speed = 12f;
    float distance = 0;
    float boundary = 5f;

    void Update()
    {
        distance = Time.deltaTime * speed;
        if (Input.GetKey(KeyCode.UpArrow) && player.transform.position.z < boundary) {
            player.transform.Translate(0,0,distance);
            //player.transform.position.z += distance;
        }
        if (Input.GetKey(KeyCode.DownArrow) && player.transform.position.z > -boundary) {
            player.transform.Translate(0, 0, -distance);
            //player.transform.position.z -= distance;
        }

    }
}
