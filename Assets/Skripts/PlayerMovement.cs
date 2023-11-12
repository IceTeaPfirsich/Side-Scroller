using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{

    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private BoxCollider2D groundCheck;
    [SerializeField] private Transform start; 
    private Rigidbody2D body;
    private bool isGrounded;
    private bool doubleJump;
    private void Awake()
    {

        body = GetComponent<Rigidbody2D>();

    }
    private void Update()
    {
        Console.WriteLine(isGrounded);
        // Jumping with space bar
        if ((isGrounded||doubleJump) && Input.GetKeyDown(KeyCode.Space))
        {
            body.velocity = new Vector2(body.velocity.x, jumpForce);
            doubleJump = isGrounded ? true : false; //If Anweisung 
            
            isGrounded = false;
        }
        // Horizontal movement
        float horizontalInput = Input.GetAxis("Horizontal");
        body.velocity = new Vector2(horizontalInput * speed, body.velocity.y);
        //Flip player when moving left-right
        if (horizontalInput < -0.01f)
        {
            transform.localScale = Vector3.one;
        }
        else if (horizontalInput > 0.01f)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
    }
    public void Respawn()
    {
        body.position = start.position;

    }
    private void FixedUpdate()
    {
        
        
    }

    // Method to check if the player is grounded
    private void IsGrounded()
    {
        doubleJump = true;
        isGrounded = true;
        
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.tag.Equals("Enviroment"))
        { IsGrounded(); }
    }
}

