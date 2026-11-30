using UnityEngine;

public class RoomDetector : MonoBehaviour
{
    public MinimapController minimap;
    public int roomNumber;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            minimap.SetActiveRoom(roomNumber);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            minimap.SetInactiveRoom(roomNumber);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Enemy") && other.CompareTag("Player"))
        {
            print("spawn the walls blud");
        }
    }
}