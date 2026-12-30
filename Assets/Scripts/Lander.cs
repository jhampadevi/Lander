using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Lander : MonoBehaviour
{
    public event EventHandler OnUpForce;
    public event EventHandler OnLeftForce;
    public event EventHandler OnRightForce;
    public event EventHandler OnBeforeForce;

    [SerializeField] private float force = 15f;
    [SerializeField] private float turnSpeed = 1.5f;
    [SerializeField] private float launchHeight = 3f;

    [SerializeField] private float softLandingMagnitude = 4f;
    [SerializeField] private float butterLandingMagnitude = 1f;
    [SerializeField] private float minDotVector = 0.90f;

    private Rigidbody2D landerRigidBody2d;
    private float referenceY;
    private bool hasLaunched = false;
    private bool isFlying  = true;
    

    private void Awake()
    {
        landerRigidBody2d = GetComponent<Rigidbody2D>();
        referenceY = transform.position.y;
    }

    private void FixedUpdate() // IS CALLED EVERY FRAME!!
    {
        OnBeforeForce?.Invoke(this,EventArgs.Empty);

        if (!hasLaunched && transform.position.y - referenceY >= launchHeight)
        {
            hasLaunched = true;
            //isFlying = true;
            Debug.Log("Launched!");
        }
        if (!isFlying)  // HAREK FRAME MA CHECK IF THE SHIP HAS LANDED OR NOT.
        {
            Debug.Log("NOT FLYING CANNOT CONTROL THE SHIP RN.");
            return;
        }


        if (Keyboard.current.wKey.isPressed)
        {

            landerRigidBody2d.AddForce(force * transform.up);
            OnUpForce?.Invoke(this,EventArgs.Empty);
        }
        if (Keyboard.current.aKey.isPressed)
        {
            landerRigidBody2d.AddTorque(turnSpeed);
            OnLeftForce?.Invoke(this, EventArgs.Empty);

        }
        if (Keyboard.current.dKey.isPressed)
        {
            landerRigidBody2d.AddTorque(-turnSpeed);
            OnRightForce?.Invoke(this, EventArgs.Empty);

        }

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!hasLaunched)
        {
            // Before launch, every contact becomes the new starting point.
            referenceY = transform.position.y;
            return;
        }

        if (!collision.gameObject.TryGetComponent(out LandingPad landingPad))
        {
            isFlying = false;  // TERRAIN MA CRASH HUDA CANNOT FLY ANYMORE.
            Debug.Log("Crashed on Terrain!");
            return;
        }

        float dotVector = Vector2.Dot(Vector2.up, transform.up);
        float impactSpeed = collision.relativeVelocity.magnitude;

        if (dotVector < minDotVector)
        {
            Debug.Log("Crash: landing angle too steep");
            isFlying = false; // CANNOT FLY
            return;
        }
        else if (impactSpeed > softLandingMagnitude)
        {
            Debug.Log("Crash: hard landing!");
            isFlying = false; // CANNOT FLY
            return;
        }

        // We reached the pad safely.
        if (impactSpeed <= butterLandingMagnitude)
        {
            //isFlying = true;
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

        //Debug.Log("Landing Angle Score: " + landingAngleScore);
        //Debug.Log("Landing Speed Score: " + landingSpeedScore);
        int totalScore = Mathf.RoundToInt((landingAngleScore + landingSpeedScore) * landingPad.getScoreMultiplier());
        Debug.Log("Total Score:"+totalScore);
    }
}
