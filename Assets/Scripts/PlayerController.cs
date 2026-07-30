using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float forwardSpeed = 8f;
    public float laneDistance = 3f;
    public float laneChangeSpeed = 10f;
    public float jumpForce = 8f;
    public float gravity = -20f;

    private int currentLane = 1; // 0 = left, 1 = center, 2 = right
    private CharacterController controller;
    private Vector3 moveDirection;
    private bool isGrounded;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        isGrounded = controller.isGrounded;
        if (isGrounded && moveDirection.y < 0)
            moveDirection.y = -1f;

        Vector3 targetPosition = transform.position;
        targetPosition.x = (currentLane - 1) * laneDistance;

        Vector3 moveVector = Vector3.zero;
        moveVector.z = forwardSpeed;
        moveVector.x = (targetPosition.x - transform.position.x) * laneChangeSpeed;

        if (Input.GetKeyDown(KeyCode.LeftArrow) && currentLane > 0)
            currentLane--;
        if (Input.GetKeyDown(KeyCode.RightArrow) && currentLane < 2)
            currentLane++;

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
            moveDirection.y = jumpForce;

        moveDirection.y += gravity * Time.deltaTime;
        controller.Move((moveVector + moveDirection) * Time.deltaTime);
    }
}
