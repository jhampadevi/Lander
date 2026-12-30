using UnityEngine;
using UnityEngine.InputSystem;

public class Lander : MonoBehaviour
{
    float force = 700f;
    float turnSpeed = 100f;
    [SerializeField] private float launchHeight = 3f; // must climb this far above the last contact to launch

    private Rigidbody2D landerRigidBody2d;
    private float referenceY;   // height of the last contact before launch
    private bool hasLaunched = false;

    private void Awake()
    {
        landerRigidBody2d = GetComponent<Rigidbody2D>();
        referenceY = transform.position.y;
    }

    private void FixedUpdate()
    {
        if (!hasLaunched && transform.position.y - referenceY >= launchHeight)
        {
            hasLaunched = true;
            Debug.Log("Launched!");
        }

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
        if (!hasLaunched)
        {
            // Before launch, every contact becomes the new starting point, so hops don't count
            referenceY = transform.position.y;
            return;
        }

        if (!collision.gameObject.TryGetComponent(out LandingPad landingPad))
        {
            Debug.Log("Crashed on Terrain!");
            return;
        }

        float softLandingMagnitude = 4f;
        float butterLandingMagnitude = 1f;
        float minDotVector = 0.90f;

        float dotVector = Vector2.Dot(Vector2.up, transform.up);
        float impactSpeed = collision.relativeVelocity.magnitude;

        if (dotVector < minDotVector)
        {
            Debug.Log("Crash: landing angle too steep");
            return;
        }
        else if (impactSpeed > softLandingMagnitude)
        {
            Debug.Log("Crash: hard landing!");
            return;
        }
        else if (impactSpeed <= butterLandingMagnitude)
        {
            Debug.Log("Smooth as butter!");
        }
        else
        {
            Debug.Log("Soft landing");
        }

        float maxScoreLandingAngle = 100f;
        float maxScoreLandingSpeed = 100f;

        // 1 = perfectly upright, 0 = at the steepest allowed angle or worse
        float uprightness = Mathf.Clamp01(1f - (1f - dotVector) * 10f);
        float landingAngleScore = maxScoreLandingAngle * uprightness;

        // 1 = no impact speed, 0 = at the soft landing limit or faster
        float gentleness = Mathf.Clamp01((softLandingMagnitude - impactSpeed) / softLandingMagnitude);
        float landingSpeedScore = maxScoreLandingSpeed * gentleness;

        Debug.Log("Landing Angle Score: " + landingAngleScore);
        Debug.Log("Landing Speed Score: " + landingSpeedScore);
    }
}