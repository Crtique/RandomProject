using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // -- Declare Variables -- //
    [Header("Player Settings")]
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float maxAirSpeed = 15f;    

    [Header("Jump Settings")]
    [SerializeField] private float jumpHeight = 15f;
    [SerializeField] private float jumpCooldown;

    [Header("Ground Check Settings")]
    [SerializeField] private float playerHeight;
    [SerializeField] private float GDrag = 5f;

    [Header("Refrances")]
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private Transform orientation;

    // -- Direction and Inputs -- //
    Vector3 move;
    float moveX;
    float moveY;

    // -- Boolean Variables -- //
    bool ableToJump = true;
    bool isGrounded;

    // -- Refrences -- //
    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
    }

    // Update is called once per frame
    void Update()
    {
        GroundChecks();
        Inputs();
        SpeedControl();
        GroundFriction();
    }

    private void FixedUpdate()
    {
        PlayerMove();
    }

    // ----- HANDLE GROUND CHECKS ----- //
    void GroundChecks()
    {
        // Check if the player is grounded
        isGrounded = Physics.Raycast(transform.position, Vector3.down, playerHeight * 0.5f + 0.2f, groundMask);
    }

    // ----- INPUT SYSTEM CONTROL ----- //
    void Inputs()
    {
        // Grab the inputs of the Horizontal and Veritcal axis
        moveX = Input.GetAxisRaw("Horizontal");
        moveY = Input.GetAxisRaw("Vertical");

        // Jumpping Input
        if (Input.GetKeyDown(KeyCode.Space) && ableToJump && isGrounded)
        {
            ableToJump = false;

            Jump();

            Invoke(nameof(JumpReset), jumpCooldown);
        }
    }

    // ----- PLAYER MOVEMENT ----- //
    private void PlayerMove()
    {
        // Calculate movement direction
        move = orientation.forward * moveY + orientation.right * moveX;

        // When we are grounded allow the player to move
        if (isGrounded)
            rb.AddForce(10f * moveSpeed * move, ForceMode.Force);
        else
            AirMove();
    }

    // ----- AIR MOVEMENT -----//
    private void AirMove()
    {
        if (move == Vector3.zero) return;

        Vector3 wishDir = move.normalized;

        Vector3 flatVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        float speed = flatVel.magnitude;

        if (speed < 0.01f)
        {
            rb.linearVelocity = wishDir * moveSpeed;
            return;
        }

        // Snap into a new direction
        Vector3 newFlatVel = wishDir * speed;

        rb.linearVelocity = new Vector3(newFlatVel.x, rb.linearVelocity.y, newFlatVel.z);

        // cap max air speed
        if (newFlatVel.magnitude > maxAirSpeed)
        {
            newFlatVel = newFlatVel.normalized * maxAirSpeed;
        }

        rb.linearVelocity = new Vector3(newFlatVel.x, rb.linearVelocity.y, newFlatVel.z);
    }

    // ----- HANDLE GROUND FRICTION ----- //
    void GroundFriction()
    {
        if (!isGrounded) return;

        Vector3 flatVel = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);

        float speed = flatVel.magnitude;

        if (speed < 0.1f) return;

        float drop = speed * GDrag * Time.deltaTime;
        float newSpeed = Mathf.Max(speed - drop, 0);

        Vector3 newVel = flatVel * (newSpeed / speed);

        rb.linearVelocity = new Vector3(newVel.x, rb.linearVelocity.y, newVel.z);
    }

    // ---- PLAYER JUMP ----- //
    void Jump()
    {
        // Reset Y velocity
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);

        rb.AddForce(transform.up * jumpHeight, ForceMode.Impulse);
    }

    // ----- RESET JUMP ----- //
    void JumpReset()
    {
        ableToJump = true;
    }

    // ----- CONTROL PLAYER SPEED ----- //
    void SpeedControl()
    {
        // Exit Function
        if (!isGrounded) return;

        Vector3 flatVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        // Limit velocity if needed
        if (flatVel.magnitude > moveSpeed)
        {
            Vector3 limitedVel = flatVel.normalized * moveSpeed;
            rb.linearVelocity = new Vector3(limitedVel.x, rb.linearVelocity.y, limitedVel.z);
        }
    }
}