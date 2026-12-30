using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private PlayerInput playerInput;
    private Rigidbody2D rb;
    [SerializeField] private float playerSpeed;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>(); // find the plane's Rigidbody2D

        playerInput = GameObject.FindGameObjectWithTag("plane").GetComponent<PlayerInput>(); // find the PlayerInput script
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        // move the player on the y axis according to their input and keep their x axis linearVelocity
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, playerInput.moveInput.y * playerSpeed); 
    }
}
