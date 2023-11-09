using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{

    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpForce = 10f;
    private Rigidbody2D body;
    private bool isGrounded;

    private void Awake()
    {
        
           body = GetComponent<Rigidbody2D>();
        
    }
        private void Update()
        {
            // Check if the player is on the ground
            isGrounded = IsGrounded();

            // Jumping with space bar
            if (isGrounded && Input.GetKeyDown(KeyCode.Space))
            {
                body.velocity = new Vector2(body.velocity.x, jumpForce);
            }
        }

        private void FixedUpdate()
        {
            // Horizontal movement
            float horizontalInput = Input.GetAxis("Horizontal");
            body.velocity = new Vector2(horizontalInput * speed, body.velocity.y);
            //Flip player when moving left-right
            if (horizontalInput < -0.01f)
                transform.localScale = Vector3.one;
            else if (horizontalInput > 0.01f)
                transform.localScale = new Vector3(-1, 1, 1);

        }

        // Method to check if the player is grounded
        private bool IsGrounded()
        {
            // You'll need to implement your logic here to check if the player is grounded
            // This could be a Physics2D.OverlapCircle() check at the player's feet, for example.
            return true; // Placeholder for grounded check
        }
    }

