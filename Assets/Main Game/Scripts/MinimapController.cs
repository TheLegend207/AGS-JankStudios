using UnityEngine;
using UnityEngine.UI;

public class MinimapController : MonoBehaviour
{
    //Minimap room images refrences
    public Image[] roomImages;

    //Colors for active and inactive rooms
    public Color activeColour = Color.yellow;
    public Color inactiveColour = Color.gray;

    public void SetActiveRoom(int roomNumber)
    {
        for (int i = 0; i < roomImages.Length; i++)
        {
            roomImages[i].color = inactiveColour;
        }

        if (roomNumber >= 1 && roomNumber <= roomImages.Length)
        {
            roomImages[roomNumber - 1].color = activeColour;
        }
    }

    public void SetInactiveRoom(int roomNumber)
    {
        if (roomNumber >= 1 && roomNumber <= roomImages.Length)
        {
            roomImages[roomNumber - 1].color = inactiveColour;
        }
    }
}
