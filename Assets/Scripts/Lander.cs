using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Lander : MonoBehaviour
{
    public event EventHandler OnUpForce;
    public event EventHandler OnLeftForce;
    public event EventHandler OnRightForce;
    public event EventHandler OnBeforeForce;
    public event Action OnCrashed;
    public event Action OnLanded;

    [Header("Speed and Thrust")]
    [SerializeField] private float force = 15f;
    [SerializeField] private float turnSpeed = 1.5f;
    [SerializeField] private float launchHeight = 3f;
    [Header("Landing Calculations")]
    [SerializeField] private float softLandingMagnitude = 4f;
    [SerializeField] private float butterLandingMagnitude = 1f;
    [SerializeField] private float minDotVector = 0.90f;

    [Header("Fuel")]
    [SerializeField] private float maxFuel = 100f;
    [SerializeField] private float startingFuel = 100f;
    [SerializeField] private float fuelUsePerSecond = 2f;
    public float CurrentFuel // only lander script can change the CurrentFuel
    {
        get; private set;
    }
    public float MaxFuel => maxFuel; //Another Script reads lander.MaxFuel, onyl lander can change the private maxFUel setting.

    private Rigidbody2D landerRigidBody2d;
    private float referenceY;
    private bool hasLaunched = false;
    private bool isFlying  = true;
    private bool hasCrashed;
    
    

    private void Awake()
    {
        landerRigidBody2d = GetComponent<Rigidbody2D>();
        referenceY = transform.position.y;
        CurrentFuel = startingFuel;
    }

    private void FixedUpdate() // IS CALLED EVERY FRAME!!
    {
        OnBeforeForce?.Invoke(this,EventArgs.Empty);

        // Physical keyboards and the on-screen Android buttons both feed the Input System Keyboard.
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }

        if (!hasLaunched && transform.position.y - referenceY >= launchHeight)
        {
            hasLaunched = true;
            //isFlying = true;
            Debug.Log("Launched!");
        }
        if (!isFlying)  // HAREK FRAME MA CHECK IF THE SHIP HAS LANDED OR NOT.
        {
            // A safe landing can be followed by another launch. A crash cannot.
            // wasPressedThisFrame means the player must press W again after landing.
            if (!hasCrashed && CurrentFuel > 0f && keyboard.wKey.wasPressedThisFrame)
            {
                isFlying = true;
                Debug.Log("Taking off again!");
            }
            else
            {
                return;
            }
        }


        if (keyboard.wKey.isPressed && CurrentFuel > 0f)
        {

            landerRigidBody2d.AddForce(force * transform.up);
            CurrentFuel -= fuelUsePerSecond * Time.fixedDeltaTime;
            CurrentFuel = Mathf.Max(CurrentFuel, 0f);
            OnUpForce?.Invoke(this,EventArgs.Empty);
        }
        if (keyboard.aKey.isPressed)
        {
            landerRigidBody2d.AddTorque(turnSpeed);
            OnLeftForce?.Invoke(this, EventArgs.Empty);

        }
        if (keyboard.dKey.isPressed)
        {
            landerRigidBody2d.AddTorque(-turnSpeed);
            OnRightForce?.Invoke(this, EventArgs.Empty);

        }

    }

    public void AddFuel (float amount)
    {
        CurrentFuel = Mathf.Clamp(CurrentFuel + amount, 0f, maxFuel); // keeps the result between zero and maxfuel
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // A collision can happen more than once during the same landing.
        // Once we have finished, ignore later contacts so sounds and score only happen once.
        if (!isFlying)
        {
            return;
        }

        if (!hasLaunched)
        {
            // Before launch, every contact becomes the new starting point.
            referenceY = transform.position.y;
            return;
        }

        if (!collision.gameObject.TryGetComponent(out LandingPad landingPad))
        {
            Crash();
            Debug.Log("Crashed on Terrain!");
            return;
        }

        float dotVector = Vector2.Dot(Vector2.up, transform.up);
        float impactSpeed = collision.relativeVelocity.magnitude;

        if (dotVector < minDotVector)
        {
            Debug.Log("Crash: landing angle too steep");
            Crash();
            return;
        }
        else if (impactSpeed > softLandingMagnitude)
        {
            Debug.Log("Crash: hard landing!");
            Crash();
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

        isFlying = false;
        OnLanded?.Invoke();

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

    private void Crash()
    {
        hasCrashed = true;
        isFlying = false;
        OnCrashed?.Invoke();
    }
    
}
