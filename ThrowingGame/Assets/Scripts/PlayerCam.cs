using UnityEngine;

public class PlayerCam : MonoBehaviour
{
    // -- Declare Variables -- //
    [SerializeField] float sensX;
    [SerializeField] float sensY;

    [SerializeField] Transform orientation;

    [Header("Camera Tilt")]
    [SerializeField] private float tiltAmount;
    [SerializeField] private float tiltStartSpeed;
    [SerializeField] private float tiltEndSpeed;

    // X and Y rotations
    float xRotation;
    float yRotation;

    public float currentTilt = 0f;
    public float currentYTilt = 0f;
    public float targetTilt = 0f;

    // --- Hide Cursor at start of the game --- //
    private void Awake()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        CameraTilt();
        MouseLook();
    }

    // How the player is able to look around using the mouse
    void MouseLook()
    {
        // Get X and Y mouse Inputs
        float mouseX = Input.GetAxisRaw("Mouse X") * Time.deltaTime * sensX;
        float mouseY = Input.GetAxisRaw("Mouse Y") * Time.deltaTime * sensY;

        yRotation += mouseX;
        xRotation -= mouseY;

        // Stop player from looking past their waste
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        // Rotate Camera and orientation
        transform.rotation = Quaternion.Euler(xRotation, yRotation, currentTilt);
        orientation.rotation = Quaternion.Euler(0, yRotation, 0);
    }

    // Tilt Camera When moving left and right
    void CameraTilt()
    {
        // Gather A && D inputs
        bool leftStrafe = Input.GetKey(KeyCode.A);
        bool rightStrafe = Input.GetKey(KeyCode.D);

        // State of tilt based on strafe direction
        if (leftStrafe && !rightStrafe)
            targetTilt = tiltAmount;
        else if (rightStrafe && !leftStrafe)
            targetTilt = -tiltAmount;
        else
            targetTilt = 0f;

        // Smooth out the tilt to make it feel better
        float smoothTilt;
        if (targetTilt == 0)
            smoothTilt = tiltEndSpeed;
        else
            smoothTilt = tiltStartSpeed;

        // Calculate the tilt of the camera
        currentTilt = Mathf.Lerp(currentTilt, targetTilt, smoothTilt * Time.deltaTime);
    }
}
