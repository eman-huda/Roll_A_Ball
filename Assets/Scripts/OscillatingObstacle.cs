using UnityEngine;

public class OscillatingObstacle : MonoBehaviour
{
    public Vector3 direction = Vector3.right; // direction of movement
    public float distance = 2f;               // how far to move
    public float speed = 2f;                  // how fast to move

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        float offset = Mathf.PingPong(Time.time * speed, distance);
        transform.position = startPos + direction.normalized * offset;
    }
}
