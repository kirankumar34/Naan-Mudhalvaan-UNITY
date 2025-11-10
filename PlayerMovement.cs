using UnityEngine;

public class control : MonoBehaviour
{
    // Use 'CharacterController' (capital C)
    public CharacterController cc; 
    public float speed = 12f;
    Animator anim;
    Vector3 moveDirection;
    public float rotationspeed;

    // Variables for gravity
    public float gravity = -10f; // You can adjust this value
    float velocityY = 0f;

    void Start()
    {
        anim = GetComponent<Animator>();
        // Use 'CharacterController' (capital C)
        cc = GetComponent<CharacterController>();
    }

    void Update()
    {
        // --- 1. Handle Grounding ---
        // Check if we are on the ground, and if so, reset vertical velocity
        if (cc.isGrounded && velocityY < 0)
        {
            velocityY = -2f; // A small negative value keeps the character stuck to the ground
        }

        // --- 2. Get Horizontal Input ---
        // Get input, keeping y at 0 for now
        moveDirection = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));
        
        // '.normalized' is a property that *returns* a new vector. 
        // You must assign it back to the variable.
        // This makes movement speed consistent in all directions.
        moveDirection = moveDirection.normalized;

        // --- 3. Handle Animation ---
        // Check for movement *before* applying speed or gravity.
        // Since 'moveDirection' is normalized, its sqrMagnitude will be 1 if moving, 0 if not.
        if (moveDirection.sqrMagnitude >= 0.1f) // Use a small threshold
        {
            anim.SetBool("isWalk", true);
        }
        else
        {
            anim.SetBool("isWalk", false);
        }

        // --- 4. Handle Rotation ---
        // Only rotate if there is input
        if (moveDirection != Vector3.zero)
        {
            Quaternion toRotation = Quaternion.LookRotation(moveDirection, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, toRotation, rotationspeed * Time.deltaTime);
        }

        // --- 5. Apply Gravity ---
        // Apply gravity continuously to the vertical velocity
        velocityY += gravity * Time.deltaTime;

        // --- 6. Combine Movement and Apply ---
        // Create the final movement vector by combining horizontal speed and vertical velocity
        Vector3 finalMove = (moveDirection * speed);
        finalMove.y = velocityY; // Apply the calculated gravity

        // Move the controller with the combined vector
        // Time.deltaTime is applied here to make movement frame-rate independent
        cc.Move(finalMove * Time.deltaTime);
    }
}