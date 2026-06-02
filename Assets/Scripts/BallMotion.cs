using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class BallMotion : MonoBehaviour
{
    public float speed = 10f;
    public Rigidbody body;
    void Start() {
        AddStartingForce();
    }
    
    Vector3 direction = Vector3.zero;

    void AddStartingForce() {
        // Setting initial movement direction
        float x = Random.value < 0.5f ? -1.0f : 1.0f;
        float z = Random.value < 0.5f ? Random.Range(-1.2f, -0.6f) : Random.Range(0.6f, 1.2f);

        direction = new Vector3(x,0,z).normalized;
        body.AddForce(speed * Time.deltaTime * direction, ForceMode.Impulse);
    }

    private void OnCollisionExit(Collision collision) {
        float vx = body.linearVelocity.x;
        float vz = body.linearVelocity.z;

        float absX = Mathf.Abs(vx);
        float absZ = Mathf.Abs(vz);

        float angle = Mathf.Atan2(absZ,absX) * Mathf.Rad2Deg;

        float clampedAngle = Mathf.Clamp(angle, 7.5f, 82.5f);

        float radianAngle = clampedAngle * Mathf.Deg2Rad;

        float newVx = Mathf.Cos(radianAngle) * Mathf.Sign(vx);
        float newVz = Mathf.Sin(radianAngle) * Mathf.Sign(vz);
        
        Vector3 clampedDirection = new Vector3(newVx,0f,newVz).normalized;
        direction = clampedDirection;
        body.linearVelocity = direction * speed;
    }

    private void FixedUpdate() {
        if (body.linearVelocity != Vector3.zero) {
            body.linearVelocity = direction * speed ;
        }
    }
}
