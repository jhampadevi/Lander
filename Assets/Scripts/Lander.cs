using UnityEngine;
using UnityEngine.InputSystem;

public class Lander : MonoBehaviour
{
    float force = 700f;
    float turnSpeed = 100f;
    private Rigidbody2D landerRigidBody2d;

    private void Awake()
    {
        landerRigidBody2d = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        if (Keyboard.current.wKey.isPressed)
        {
            landerRigidBody2d.AddForce(force * transform.up * Time.fixedDeltaTime);
        }
        if (Keyboard.current.aKey.isPressed)
        {
            landerRigidBody2d.AddTorque(turnSpeed * Time.fixedDeltaTime);
        }
        if (Keyboard.current.dKey.isPressed)
        {
            landerRigidBody2d.AddTorque(-turnSpeed * Time.fixedDeltaTime);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        float softLandingMagnitude = 4f;
        float butterLandingMagnitude = 1f;
        float minDotVector = 0.90f;

        float dotVector = Vector2.Dot(Vector2.up, transform.up);
        float impactSpeed = collision.relativeVelocity.magnitude;

        if (dotVector < minDotVector)
        {
            Debug.Log("Crash: landing angle too steep");
        }
        else if (impactSpeed > softLandingMagnitude)
        {
            Debug.Log("Crash: hard landing!");
        }
        else if (impactSpeed <= butterLandingMagnitude)
        {
            Debug.Log("Smooth as butter!");
        }
        else
        {
            Debug.Log("Soft landing");
        }
    }
}