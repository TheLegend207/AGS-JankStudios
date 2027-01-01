using System;
using UnityEngine;
using UnityEngine.UI;

public class RandomisedAttacks : MonoBehaviour
{
    [Header("Projectile Settings")]
    public GameObject projectilePrefab;
    public Transform shootPoint;
    public float projectileSpeed;
    public PlayerController playerController;

    [Header("Card Handling")]
    public bool readyToDrawCard;
    public bool readyToUseCard;
    public string[] cards = { "fireball", "naturesFavour", "waterBomb", "zap", "vineWhip", "fireWall"};
    public int drawRandomCard;
    public string selectedCard;
    public string cardToSwapOut;
    public string cardToSwapIn;
    public int cardSwapArrayNumber;

    [Header("Card Visuals")]
    public GameObject fireballCard;
    public GameObject naturesFavourCard;
    public GameObject taserCard;
    public GameObject zapCard;
    public GameObject vineWhipCard;
    public GameObject tsunamiCard;
    public GameObject waterBombCard;
    public GameObject fireWallCard;
    public GameObject flamethrowerCard;

    [Header("Mana System")]
    public int maxMana = 100;
    public int currentMana;
    public float manaRegen;
    public float manaRegenTimer;
    public Image manaBar;


    [Header("Armsleeve System")]
    public Material fireballMat;
    public Material naturesFavourMat;
    public Material waterBombMat;
    public Material zapMat;
    public Material vineWhipMat;
    public Material fireWallMat;
    public Material taserMat;
    public Material tsunamiMat;
    public Material flamethrowerMat;
    public Material emptyMat;
    public Material matTransfer;
    public ArmSleeveHandler armSleeveHandler;

    void Start()
    {
        currentMana = maxMana;
        UpdateManaUI();
        ResetHand();
    }

    // Update is called once per frame
    void Update()
    {
        //TO REMOVE AFTER TESTING
        if (Input.GetKeyDown(KeyCode.F))
        {
            SwapCard();
        }
        // ----------------------

        //Mana regen system using delta time (float) converted into mana (int)
        //manaRegenTimer = time elapsed, manaRegen = time to regen 1 mana
        manaRegenTimer += Time.deltaTime;
        if (manaRegenTimer >= manaRegen)
        {
            manaRegenTimer = 0f;
            currentMana += 1;
            if (currentMana > maxMana)
            {
                currentMana = maxMana;
            }
            UpdateManaUI();
        }
        //Randomised card drawing system using array
        //  [MAY HAVE TO COMBINE 2 FUNCTIONS MENTIONED ABOVE]
        //  [TO CHANGE "1-6" TO CARD NAMES AFTER TESTING]
        //If player can draw a card (card handler) and has sufficient mana (mana system)
        if (readyToDrawCard == true && currentMana > 10)
        {
            if (Input.GetMouseButtonDown(0))
            {
                //Consumes mana and moves to card drawn phase
                readyToDrawCard = false;
                readyToUseCard = true;
                currentMana -= 10;
                //Draws a random number from the array length, then draws the card name + info for that selected number
                drawRandomCard = UnityEngine.Random.Range(0, cards.Length);
                selectedCard = cards[drawRandomCard];
                Debug.Log("drawn card number = " + drawRandomCard); //can remove after
                Debug.Log("drawn card name = "+ selectedCard); //can remove after
                UpdateManaUI();
                ShowSelectedCard();
            }
            //Drawing cards from armsleeve system by pressing 1,2 or 3
            //matTransfer is a variable used for storing and retrieving materials between armsleevehandler and this script
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                matTransfer = armSleeveHandler.cardHolder1;
                armSleeveHandler.cardHolder1 = emptyMat;
                drawFromArm();
            }
            if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                matTransfer = armSleeveHandler.cardHolder2;
                armSleeveHandler.cardHolder2 = emptyMat;
                drawFromArm();
            }
            if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                matTransfer = armSleeveHandler.cardHolder3;
                armSleeveHandler.cardHolder3 = emptyMat;
                drawFromArm();
            }
        }
        //Card use system using switch case / if statements to produce different effects based on the current card
        else if (readyToUseCard == true)
        {
            if (Input.GetMouseButtonDown(0))
            {
                //Different effect when using the card based on which card is drawn (selectedCard)
                switch (selectedCard)
                {
                    case "fireball":
                        print("Fireball");
                        Fireball();
                        ResetHand();
                        break;
                    case "naturesFavour":
                        print("NaturesFavour");
                        NaturesFavour();
                        ResetHand();
                        break;
                    case "waterBomb":
                        print("Water Bomb");
                        WaterBomb();
                        ResetHand();
                        break;
                    case "zap":
                        print("Zap");
                        Zap();
                        ResetHand();
                        break;
                    case "vineWhip":
                        print("VineWhip");
                        VineWhip();
                        ResetHand();
                        break;
                    case "fireWall":
                        print("Fire Wall");
                        FireWall();
                        ResetHand();
                        break;
                    case "taser":
                        print("Taser");
                        Taser();
                        ResetHand();
                        break;
                    case "tsunami":
                        print("Tsunami");
                        Tsunami();
                        ResetHand();
                        break;
                    case "flamethrower":
                        print("Flamethrower");
                        Flamethrower();
                        ResetHand();
                        break;
                }
            }
            //Storing of cards in armsleeve slot 1, 2 and 3
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                GetCardMaterial();
                armSleeveHandler.cardHolder1 = matTransfer;
                armSleeveHandler.UpdateSleeveCards();
                ResetHand();
            }
            else if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                GetCardMaterial();
                armSleeveHandler.cardHolder2 = matTransfer;
                armSleeveHandler.UpdateSleeveCards();
                ResetHand();
            }
            else if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                GetCardMaterial();
                armSleeveHandler.cardHolder3 = matTransfer;
                armSleeveHandler.UpdateSleeveCards();
                ResetHand();
            }
        }
    }
    //Uses matTransfer variable to determine which card is stored in the armsleeve slot
    //Consumes mana to draw and moves to card drawn phase
    void drawFromArm()
    {
        if(matTransfer == emptyMat)
        {
            return;        
        }
        readyToDrawCard = false;
        readyToUseCard = true;
        //CONSIDER REMOVING MANA COST FOR DRAWING FROM ARM
        currentMana -= 10;
        //----------------------------------------
        if (matTransfer == fireballMat)
        {
            selectedCard = "fireball";
        }
        else if (matTransfer == naturesFavourMat)
        {
            selectedCard = "naturesFavour";
        }
        else if (matTransfer == waterBombMat)
        {
            selectedCard = "waterBomb";
        }
        else if (matTransfer == zapMat)
        {
            selectedCard = "zap";
        }
        else if (matTransfer == vineWhipMat)
        {
            selectedCard = "vineWhip";
        }
        else if (matTransfer == fireWallMat)
        {
            selectedCard = "fireWall";
        }
        else if (matTransfer == taserMat)
        {
            selectedCard = "taser";
        }
        else if (matTransfer == tsunamiMat)
        {
            selectedCard = "tsunami";
        }
        else if (matTransfer == flamethrowerMat)
        {
            selectedCard = "flamethrower";
        }
        armSleeveHandler.UpdateSleeveCards();
        ShowSelectedCard();
    }
    //Shows different card designs for each card using a switch case for each card
    void ShowSelectedCard()
    {
        switch (selectedCard)
        {
            case "fireball":
                fireballCard.SetActive(true);
                break;
            case "naturesFavour":
                naturesFavourCard.SetActive(true);
                break;
            case "waterBomb":
                waterBombCard.SetActive(true);
                break;
            case "zap":
                zapCard.SetActive(true);
                break;
            case "vineWhip":
                vineWhipCard.SetActive(true);
                break;
            case "fireWall":
                fireWallCard.SetActive(true);
                break;
            case "taser":
                taserCard.SetActive(true);
                break;
            case "tsunami":
                tsunamiCard.SetActive(true);
                break;
            case "flamethrower":
                flamethrowerCard.SetActive(true);
                break;
        }
    }
    //Resets the hand by hiding the card designs and returning to no card drawn phase
    void ResetHand()
    {
        readyToDrawCard = true;
        readyToUseCard = false;
        fireballCard.SetActive(false);
        naturesFavourCard.SetActive(false);
        taserCard.SetActive(false);
        zapCard.SetActive(false);
        vineWhipCard.SetActive(false);
        tsunamiCard.SetActive(false);
        waterBombCard.SetActive(false);
        fireWallCard.SetActive(false);
        flamethrowerCard.SetActive(false);
    }
    //Update visual mana indicator on screen
    private void UpdateManaUI()
    {
        manaBar.fillAmount = (float)currentMana / maxMana;
    }
    //Retrieves the material infomation for currently drawn card (selectedCard)
    //Applies the material infomation to matTransfer variable to reference armsleevehandler script
    void GetCardMaterial()
    {
        switch (selectedCard)
        {
            case "fireball":
                matTransfer = fireballMat;
                break;
            case "naturesFavour":
                matTransfer = naturesFavourMat;
                break;
            case "waterBomb":
                matTransfer = waterBombMat;
                break;
            case "zap":
                matTransfer = zapMat;
                break;
            case "vineWhip":
                matTransfer = vineWhipMat;
                break;
            case "fireWall":
                matTransfer = fireWallMat;
                break;
            case "taser":
                matTransfer = taserMat;
                break;
            case "tsunami":
                matTransfer = tsunamiMat;
                break;
            case "flamethrower":
                matTransfer = flamethrowerMat;
                break;
        }
    }

    void SwapCard()
    {
        cardSwapArrayNumber = Array.IndexOf(cards, cardToSwapOut);
        cards[cardSwapArrayNumber] = cardToSwapIn;
    }

    //Card functions
    void Fireball()
    {
        GameObject projectile = Instantiate(projectilePrefab, shootPoint.position, shootPoint.rotation);
        Rigidbody rb = projectile.GetComponent<Rigidbody>();
        rb.linearVelocity = shootPoint.forward * projectileSpeed;
        ResetHand();
    }
    void NaturesFavour()
    {
        playerController.TakeDamage(-10);
        UpdateManaUI();
        ResetHand();
    }
    void Taser()
    {
        GameObject projectile = Instantiate(projectilePrefab, shootPoint.position, shootPoint.rotation);
        Rigidbody rb = projectile.GetComponent<Rigidbody>();
        rb.linearVelocity = shootPoint.forward * projectileSpeed;
        ResetHand();
    }
    void Zap()
    {
        GameObject projectile = Instantiate(projectilePrefab, shootPoint.position, shootPoint.rotation);
        Rigidbody rb = projectile.GetComponent<Rigidbody>();
        rb.linearVelocity = shootPoint.forward * projectileSpeed;
        ResetHand();
    }
    void VineWhip()
    {
        GameObject projectile = Instantiate(projectilePrefab, shootPoint.position, shootPoint.rotation);
        Rigidbody rb = projectile.GetComponent<Rigidbody>();
        rb.linearVelocity = shootPoint.forward * projectileSpeed;
        ResetHand();
    }
    void Tsunami()
    {
        GameObject projectile = Instantiate(projectilePrefab, shootPoint.position, shootPoint.rotation);
        Rigidbody rb = projectile.GetComponent<Rigidbody>();
        rb.linearVelocity = shootPoint.forward * projectileSpeed;
        ResetHand();
    }
    void WaterBomb()
    {
        GameObject projectile = Instantiate(projectilePrefab, shootPoint.position, shootPoint.rotation);
        Rigidbody rb = projectile.GetComponent<Rigidbody>();
        rb.linearVelocity = shootPoint.forward * projectileSpeed;
        ResetHand();
    }
    void FireWall()
    {
        playerController.shieldActive = true;
        ResetHand();
    }
    void Flamethrower()
    {
        ResetHand();
    }
}
