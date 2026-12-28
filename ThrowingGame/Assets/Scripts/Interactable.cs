using UnityEngine;
using UnityEngine.UI;

public class Interactable : MonoBehaviour
{
    [Header("Throwing Settings")]
    [SerializeField] private float throwForce;         // The force it takes to throw and object
    [SerializeField] private float maxChargeTime;      // The hights Time to charge up
    [SerializeField] private float maxThrowMultiplier; // the highest multiplier to throw and object

    [Header("Pick Up Settings")]
    [SerializeField] private float maxDistance = 3f; // The farthest distance to pick up something

    [Header("UI Settings")]
    [SerializeField] private Image fillBar; // fillbar for when we are charging up to throw

    private float distnace;    // Used to calculate the distance the plaeyr is from objects
    public float chargeTime;   // The time it takes to charge up a throw

    private bool isHolding = false;    // Bool to check weather we are holding the object or not
    public bool isCharging = false;    // Bool to check if we are currently charging or not

    TempParent tempParent;  // Refrence to the TempParent singleton
    Rigidbody rb;           // Refrence to objects Ridigidbody

    private void Awake()
    {
        // Auto assign the fill bar to all object that are able to be thrown
        // Being objects that have this script
        GameObject fillBarObj = GameObject.Find("Chargebar");
        if (fillBarObj != null)
        {
            fillBar = fillBarObj.GetComponent<Image>();
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        tempParent = TempParent.Instance;

        // Set the fill bar to zero no mater what
        fillBar.fillAmount = 0f;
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
            rb.isKinematic = true;

            // Attach object to the holding posistion of the playerw
            this.transform.SetParent(tempParent.transform);

        }
    }

    private void OnMouseUp()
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

        // Start the charged throwing 
        if (Input.GetMouseButtonDown(1))
        {
            isCharging = true;
            chargeTime = 0f;

            Debug.Log("Started charging");
        }

        // increase the charge time
        if (isCharging && Input.GetMouseButton(1))
        {
            chargeTime += Time.deltaTime;

            chargeTime = Mathf.Clamp(chargeTime, 0f, maxChargeTime);

            // Begin filling up the fillBar
            fillBar.fillAmount = chargeTime;
        }

        // Once the mouse button is lifted trhow the object
        if (isCharging && Input.GetMouseButtonUp(1))
        {
            Debug.Log("Throwing with charge: " + chargeTime);
            Throw();
            
            // Reset fillBar after we have thrown the object
            fillBar.fillAmount = 0f;
            return;
        }
    }

    private void Drop()
    {
        if (isHolding)
        {
            if (!isHolding) return;

            isHolding = false;

            // Detach from the player.
            transform.SetParent(null);

            // Re-enable physics.
            rb.isKinematic = false;
            rb.useGravity = true;
        }
    }

    private void Throw()
    {
        if (!isHolding) return;

        // calculate the strength of the throw
        float chargePercent = chargeTime / maxChargeTime;

        float finalThrowForce = throwForce * Mathf.Lerp(1f, maxThrowMultiplier, chargePercent);

        Debug.Log("Charge Time: " + chargeTime);
        Debug.Log("Charge Percentage: " + chargePercent * 100f + "%");
        Debug.Log("Final Throw Force: " + finalThrowForce);

        // store the driection we are throwing in
        Vector3 throwDirection = tempParent.transform.forward;

        // Drop the object
        Drop();

        // Apply the throwing force
        rb.AddForce(throwDirection * finalThrowForce, ForceMode.Impulse);

        // reset chargeTime
        chargeTime = 0f;
        isCharging = false;
    }
}
