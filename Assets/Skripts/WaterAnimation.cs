using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaterAnimation : MonoBehaviour
{
    public float speed = 1.0f;
    public float magnitude = 0.1f;

    private Vector3 initialPosition;

    void Start()
    {
        initialPosition = transform.position;
    }

    void Update()
    {
        float yOffset = Mathf.Sin(Time.time * speed) * magnitude;
        transform.position = new Vector3(transform.position.x, initialPosition.y + yOffset, transform.position.z);
    }
}
