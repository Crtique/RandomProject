using UnityEngine;

public class CollisionDetection : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (gameObject.CompareTag("Truck") && other.gameObject.CompareTag("Box"))
        {
            // Increase a counter

            // Destroy the Box or in the case add to the pool pretty much
            Destroy(other.gameObject);
        }
    }
}
