using UnityEngine;

public class ProjectileMovement : MonoBehaviour
{
    public float speed = 10f;
    public float maxDistance = 50f;
    public int damage = 50;

    //Make sure the direction of the bullet is the same as the player
    private enum Direction { Left, Right };
    private Direction playerDirection;

    private Vector2 startPosition;

    void Start()
    {
        startPosition = transform.position;

        //set playerDirection correctly
        if (GameObject.FindWithTag("Player").transform.localScale.x > 0)
        {
            playerDirection = Direction.Left;
        }
        else
        {
            playerDirection = Direction.Right;
        }
    }

    void Update()
    {
        //translate the bullet based on the direction of the player
        if (playerDirection == Direction.Left)
        {
            transform.Translate(Vector2.left * speed * Time.deltaTime);
        }
        else
        {
            transform.Translate(Vector2.right * speed * Time.deltaTime);
        }

        if (Vector2.Distance(startPosition, transform.position) >= maxDistance)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D hitInfo)
    {
        if(hitInfo.gameObject.tag == "Player")
        {
            return;
        }
       HealthController health = hitInfo.GetComponent<HealthController>();
       if (health != null)
        {
           health.TakeDamage(damage);
        }
        Destroy(gameObject);
    }
}
