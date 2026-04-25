using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float forwardSpeed = 5f;
    public float laneDistance = 3f;
    public float sideSpeed = 10f;

    private int currentLane = 0;

    private bool canControl = false;
    private float controlTimer = 0f;

    public float minTime = 2f;
    public float maxTime = 4f;
    private float nextMoveTime;

    void Start()
    {
        SetNextRandomTime();
    }

    void Update()
    {
        transform.Translate(Vector3.forward * forwardSpeed * Time.deltaTime);

        if (Time.time >= nextMoveTime)
        {
            RandomMove();
            SetNextRandomTime();
        }

        if (canControl)
        {
            controlTimer -= Time.deltaTime;

            if (Input.GetKey(KeyCode.A) && currentLane > -1)
                currentLane--;

            if (Input.GetKey(KeyCode.D) && currentLane < 1)
                currentLane++;

            if (controlTimer <= 0f)
            {
                canControl = false;
            }
        }

        Vector3 targetPosition = new Vector3(
            currentLane * laneDistance,
            transform.position.y,
            transform.position.z
        );

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            sideSpeed * Time.deltaTime
        );
    }

    public void EnableControl(float duration)
    {
        canControl = true;
        controlTimer = duration;
    }

    void RandomMove()
    {
        int randomDirection = Random.Range(0, 3);

        if (randomDirection == 0 && currentLane > -1)
            currentLane--;

        if (randomDirection == 2 && currentLane < 1)
            currentLane++;
    }

    void SetNextRandomTime()
    {
        nextMoveTime = Time.time + Random.Range(minTime, maxTime);
    }
}