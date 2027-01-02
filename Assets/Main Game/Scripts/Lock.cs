using UnityEngine;

public class Lock : MonoBehaviour
{
    public Key key;
    bool playerInside = false;

    void Update()
    {
        if (playerInside && key.pickedUp && Input.GetKeyDown(KeyCode.E))
        {
            Destroy(gameObject); // delete the lock
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) playerInside = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) playerInside = false;
    }
}
