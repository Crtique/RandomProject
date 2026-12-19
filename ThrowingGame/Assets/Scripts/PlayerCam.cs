using UnityEngine;

public class PlayerCam : MonoBehaviour
{
    // -- Declare Variables -- //
    [SerializeField] float sensX;
    [SerializeField] float sensY;

    [SerializeField] Transform orientation;

    // X and Y rotations
    float xRotation;
    float yRotation;

    // --- Hide Cursor at start of the game --- //
    private void Awake()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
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
        transform.rotation = Quaternion.Euler(xRotation, yRotation, 0);
        orientation.rotation = Quaternion.Euler(0, yRotation, 0);
    }
}
