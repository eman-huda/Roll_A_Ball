using UnityEngine;

public class SwingingHammer : MonoBehaviour
{
    public float swingSpeed = 50f;   
    public float swingAngle = 45f;   
    public int speed;

    public float startAngle;

    void Start()
    {
        startAngle = transform.eulerAngles.z;
    }

    void Update()
    {
        float angle = startAngle + Mathf.Sin(Time.time * swingSpeed * Mathf.Deg2Rad) * swingAngle;
        transform.rotation = Quaternion.Euler(0, angle, 0); // rotates around Y axis
    }
}
