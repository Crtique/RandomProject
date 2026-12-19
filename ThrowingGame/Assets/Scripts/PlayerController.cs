using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // -- Declare Variables -- //
    [Header("Player Control")]
    [SerializeField] float moveSpeed = 10f;
    [SerializeField] Transform orientation;

    [Header("Jump & Ground Slam Control")]
    [SerializeField] float jumpHeight = 15f;
    [SerializeField] float jumpCooldown;
    [SerializeField] float slamSpeed = 20f;
    [SerializeField] float slamCooldown;

    [Header("Ground Control")]
    [SerializeField] float playerHeight;
    [SerializeField] float GDrag = 5f;
    [SerializeField] LayerMask groundMask;

    [SerializeField] float bhopWindow = 0.1f;
    [SerializeField] float maxAirSpeed = 100f;

    Vector3 move;
    float moveX;
    float moveY;

    bool ableToJump = true;
    bool isGrounded;

    float lastGroundedTime;

    bool wasGrounded;
    bool PreserveSpeed => Input.GetKey(KeyCode.Space) && Time.time - lastGroundedTime < bhopWindow;

    // -- Components -- //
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

        if (isGrounded && !wasGrounded)
        {
            lastGroundedTime = Time.time;
            ableToJump = true;
        }

        wasGrounded = isGrounded;
    }

    // ----- INPUT SYSTEM CONTROL ----- //
    void Inputs()
    {
        moveX = Input.GetAxisRaw("Horizontal");
        moveY = Input.GetAxisRaw("Vertical");

        // When to jump
        if (Input.GetKey(KeyCode.Space) && ableToJump && isGrounded)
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

    // ----- HANDLE GROUND FRICTION FOR BETTER BHOP ----- //
    void GroundFriction()
    {
        if (!isGrounded) return;

        // if bhopping, don't apply friction
        if (PreserveSpeed) return;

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
        if (PreserveSpeed) return;

        Vector3 flatVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        // Limit velocity if needed
        if (flatVel.magnitude > moveSpeed)
        {
            Vector3 limitedVel = flatVel.normalized * moveSpeed;
            rb.linearVelocity = new Vector3(limitedVel.x, rb.linearVelocity.y, limitedVel.z);
        }
    }
}