using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float forwardSpeed = 14f;
    public float laneDistance = 3f;
    public float laneChangeSpeed = 12f;
    public float jumpForce = 8f;

    private Rigidbody rb;
    private int currentLane = 1; // 0 = left, 1 = middle, 2 = right
    private bool isGrounded = true;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Move left
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            currentLane--;

            if (currentLane < 0)
            {
                currentLane = 0;
            }
        }

        // Move right
        if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            currentLane++;

            if (currentLane > 2)
            {
                currentLane = 2;
            }
        }

        // Jump
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded == true)
        {
            isGrounded = false;
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    void FixedUpdate()
    {
        float targetX = (currentLane - 1) * laneDistance;

        Vector3 currentPosition = rb.position;

        // Smooth movement only for left/right lane changing
        float newX = Mathf.Lerp(
            currentPosition.x,
            targetX,
            laneChangeSpeed * Time.fixedDeltaTime
        );

        // Direct forward movement for proper runner speed
        float newZ = currentPosition.z + forwardSpeed * Time.fixedDeltaTime;

        Vector3 newPosition = new Vector3(
            newX,
            currentPosition.y,
            newZ
        );

        rb.MovePosition(newPosition);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "Road")
        {
            isGrounded = true;
        }
    }
}