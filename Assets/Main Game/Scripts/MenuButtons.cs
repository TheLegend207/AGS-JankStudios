using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuButtons : MonoBehaviour
{
    public void Start()
    {
        SceneManager.LoadScene("Level 1");
    }

    //Not sure if you want to make a UI pop up or just lead to a different scene so this is empty for now
    public void Logbook()
    {

    }

    public void Exit()
    {
        Application.Quit();
    }
}
    