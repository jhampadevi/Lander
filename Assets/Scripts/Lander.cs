using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using static TMPro.SpriteAssetUtilities.TexturePacker_JsonArray;
using static Unity.Collections.Unicode;

public class Lander : MonoBehaviour
{
    float force = 700f;
    float turnSpeed = 100f;
    private Rigidbody2D landerRigidBody2d; // Stores the Rigidbody2D component in a variable so it can be reused.

    private void Awake() // Runs once when the game object is created
    { 
        landerRigidBody2d = GetComponent<Rigidbody2D>();// Finds the Rigidbody2D attached to this same game object,and saves it in landerRigidBody2d.
    }

    /*FixedUpdate is used for physics calculations such as movement, forces, and collisions. FixedUpdate() runs at a consistent physics interval.
•	 Update() runs once per frame, and frame timing can vary.
    */
    private void FixedUpdate()
    {
        
        if (Keyboard.current.wKey.isPressed)
        {
            landerRigidBody2d.AddForce(force * transform.up * Time.deltaTime);
        }
        //if (Keyboard.current.sKey.isPressed)
        //{
        //    landerRigidBody2d.AddForce(-transform.up * Time.deltaTime);
        //}
        if (Keyboard.current.aKey.isPressed)
        {
            landerRigidBody2d.AddTorque(+turnSpeed*Time.deltaTime);
        }
        if (Keyboard.current.dKey.isPressed)
        {
            landerRigidBody2d.AddTorque(-turnSpeed * Time.deltaTime);
        }
    }
}
