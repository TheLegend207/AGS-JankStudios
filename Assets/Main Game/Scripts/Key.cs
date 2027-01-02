using UnityEngine;

public class Key : MonoBehaviour
{
    public bool pickedUp = false;

    private void OnTriggerEnter(Collider other)
    {
        pickedUp = true;
        gameObject.SetActive(false);
    }
}
