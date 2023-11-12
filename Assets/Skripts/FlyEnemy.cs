using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlyEnemy : MonoBehaviour

{
    public float speed = 5f; // Geschwindigkeit der Bewegung
    public float leftBoundary = -5f; // Linke Grenze des Flugwegs
    public float rightBoundary = 5f; // Rechte Grenze des Flugwegs
    public float constantYPosition = 3f; // Y-Position, auf der der Vogel bleiben soll

    private int direction = 1; // Richtung des Flugs: 1 für rechts, -1 für links

    void Update()
    {
        // Bewege den Vogel nach rechts oder links, abhängig von der Richtung
        transform.Translate(Vector3.right * direction * speed * Time.deltaTime);

        // Setze die Y-Position auf den konstanten Wert
        transform.position = new Vector3(transform.position.x, constantYPosition, transform.position.z);

        // Überprüfe, ob der Vogel die Grenze erreicht hat
        if (direction == 1 && transform.position.x > rightBoundary)
        {
            ChangeDirection(); // Ändere die Richtung, wenn die rechte Grenze erreicht ist
        }
        else if (direction == -1 && transform.position.x < leftBoundary)
        {
            ChangeDirection(); // Ändere die Richtung, wenn die linke Grenze erreicht ist
        }
    }

    void ChangeDirection()
    {
        direction *= -1; // Ändere die Richtung
    }
}


