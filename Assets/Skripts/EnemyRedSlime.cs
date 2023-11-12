using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyRedSlime : MonoBehaviour
{
    public float moveSpeed = 5f; // Geschwindigkeit des Slimes
    public float jumpForce = 10f; // Sprungkraft des Slimes
    public bool moveRight = true; // Startbewegungsrichtung
    public float jumpInterval = 5f; // Intervall zwischen den Sprüngen in Sekunden

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        StartCoroutine(RandomJump());
    }

    void FixedUpdate()
    {
        // Slime in die entsprechende Richtung bewegen
        if (moveRight)
            rb.velocity = new Vector2(moveSpeed, rb.velocity.y);
        else
            rb.velocity = new Vector2(-moveSpeed, rb.velocity.y);
    }

    IEnumerator RandomJump()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(jumpInterval - 2f, jumpInterval + 2f));

            // Slime nach oben springen lassen
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);

            yield return new WaitForSeconds(0.5f);

            // Slime wieder nach unten fallen lassen
            rb.velocity = new Vector2(rb.velocity.x, -jumpForce);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Wenn der Slime eine Wand trifft, die Richtung umkehren
        if (collision.gameObject.CompareTag("Wall"))
        {
            moveRight = !moveRight;
        }
    }
}
