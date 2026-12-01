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
