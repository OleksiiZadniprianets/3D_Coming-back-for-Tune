using UnityEngine;

public class MovingObstacle : MonoBehaviour
{
    public float moveSpeed = 2f;
    private int direction = 1;

    void Update()
    {
        transform.Translate(Vector3.right * direction * moveSpeed * Time.deltaTime);

        if (transform.position.x > 2)
            direction = -1;

        if (transform.position.x < -2)
            direction = 1;
    }
}