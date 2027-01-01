using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopManager : MonoBehaviour
{
    public GameObject mainUI;
    public GameObject shopPanel;
    public GameObject interactText;
    private bool playerInRange = false;
    private bool isShopOpen = false;

    //When replacing current card with new one
    public RandomisedAttacks randomisedAttacks;
    public GameObject replacePanel;
    public TMP_Text titleText;
    public Image[] slotImages;
    public Sprite[] cardSprites;
    private int newCardNum;
    private string newCard;

    private string[]
        cardNames = { "fireball", "naturesFavour", "waterBomb", "zap", "vineWhip", "fireWall", "taser", "tsunami", "flamethrower" };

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
        randomisedAttacks.enabled = false;
    }

    public void CloseShop()
    {
        isShopOpen = false;
        mainUI.SetActive(true);
        shopPanel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        interactText.SetActive(true);
        randomisedAttacks.enabled = true;
    }

    public void OpenReplacePanel(int cardNumber)
    {
        newCardNum = cardNumber;
        titleText.text = "Replace which card with " + cardNames[newCardNum - 1] + "?";

        //Shows the pictures of the 6 cards currently in rotation
        for (int i = 0; i < slotImages.Length; i++)
        {
            string currentCard = randomisedAttacks.cards[i];

            int cardIndex = System.Array.IndexOf(cardNames, currentCard);

                slotImages[i].sprite = cardSprites[cardIndex];
        }

        replacePanel.SetActive(true);
    }

    //NEW: called by the 6 buttons, slot is 0 to 5
    public void ReplaceCard(int slot)
    {
        newCard = cardNames[newCardNum - 1];
        randomisedAttacks.cards[slot] = newCard;
        replacePanel.SetActive(false);
    }
}   
