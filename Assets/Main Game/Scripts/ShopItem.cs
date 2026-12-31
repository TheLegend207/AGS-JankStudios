using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class ShopItem : MonoBehaviour
{
    public LevelManager levelManager;
    public int itemPrice;
    public TMP_Text priceText;
    private Color originalColor;

    public int cardNumber;
    public ShopManager shopManager;

    void Start()
    {
        originalColor = priceText.color;
    }

    public void BuyItem()
    {
        if (levelManager.currentCurrency >= itemPrice)
        {
            levelManager.AddCurrency(-itemPrice);
            gameObject.SetActive(false);

            if (cardNumber > 0)
            {
                shopManager.OpenReplacePanel(cardNumber);
            }
        }
        else
        {
            StopAllCoroutines();
            StartCoroutine(InsufficientFunds());
        }
    }

    IEnumerator InsufficientFunds()
    {
        priceText.color = Color.red;
        yield return new WaitForSeconds(0.5f);
        priceText.color = originalColor;
    }
}
