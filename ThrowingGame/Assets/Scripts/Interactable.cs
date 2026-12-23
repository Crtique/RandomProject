using UnityEngine;

public class Interactable : MonoBehaviour
{
    [SerializeField] private float throwForce = 600f;
    [SerializeField] private float maxDistance = 3f;
    float distnace;

    bool isHolding = false;

    TempParent tempParent;
    Rigidbody rb;

    Vector3 objectPos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        tempParent = TempParent.Instance;
    }

    // Update is called once per frame
    void Update()
    {
        if (isHolding)
            Hold();
    }

    private void OnMouseDown()
    {
        // Check if the holding posistion exist
        if (tempParent == null) return;

        // Calculate distance to the player
        distnace = Vector3.Distance(this.transform.position, tempParent.transform.position);

        // Pickup object
        if (distnace <= maxDistance && !isHolding)
        {
            isHolding = true;

            // Disable Physics
            rb.useGravity = false;
            rb.detectCollisions = true;

            // Attach object to the holding posistion of the player
            this.transform.SetParent(tempParent.transform);

        }
    }

    private void OnMouseUp()
    {
        Drop();
    }

    private void OnMouseExit()
    {
        Drop();
    }

    private void Hold()
    {
        distnace = Vector3.Distance(this.transform.position, tempParent.transform.position);

        if (distnace >= maxDistance)
        {
            Drop();
            return;
        }

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        if (Input.GetMouseButtonDown(1))
        {
            // Throw
            rb.AddForce(tempParent.transform.forward * throwForce, ForceMode.Impulse);
            Drop();
        }
    }

    private void Drop()
    {
        if (isHolding)
        {
            isHolding = false;
            objectPos = this.transform.position;
            this.transform.position = objectPos;
            this.transform.SetParent(null);
            rb.useGravity = true;
        }
    }
}
