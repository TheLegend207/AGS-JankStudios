using UnityEngine;

public class ShopManager : MonoBehaviour
{
    public GameObject mainUI;
    public GameObject shopPanel;
    public GameObject interactText;
    private bool playerInRange = false;
    private bool isShopOpen = false;

    void Start()
    {
        shopPanel.SetActive(false);
        interactText.SetActive(false);
        mainUI.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            if (isShopOpen)
            {
                CloseShop();
            }
            else
            {
                OpenShop();
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            interactText.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            interactText.SetActive(false);
        }

        if (isShopOpen)
        {
            CloseShop();
            interactText.SetActive(false);
        }
    }

    public void OpenShop()
    {
        isShopOpen = true;
        mainUI.SetActive(false);
        shopPanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        interactText.SetActive(false);
    }

    public void CloseShop()
    {
        isShopOpen = false;
        mainUI.SetActive(true);
        shopPanel.SetActive(false);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        interactText.SetActive(true);
    }
}
