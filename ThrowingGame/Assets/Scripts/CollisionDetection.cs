using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CollisionDetection : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI counterText;
    [SerializeField] private int counter = 0;
    [SerializeField] private int maxCounter;
    private void Start()
    {
        counterText.text = string.Format("{0}/{1}", counter, maxCounter);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (gameObject.CompareTag("Truck") && other.gameObject.CompareTag("Box"))
        {
            // Increase a counter
            counter++;
            counterText.text = string.Format("{0}/{1}", counter, maxCounter);

            if (counter == maxCounter)
            {
                Debug.Log("All Boxes Aquiered");
            }

            // Destroy the Box or in the case add to the pool pretty much
            Destroy(other.gameObject);
        }
    }
}
