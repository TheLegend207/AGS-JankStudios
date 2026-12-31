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
    public string[] cards = { "1", "2", "3", "4", "5", "6"};
    public int drawRandomCard;
    public string selectedCard;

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
    public Material taserMat;
    public Material zapMat;
    public Material vineWhipMat;
    public Material tsunamiMat;
    public Material waterBombMat;
    public Material fireWallMat;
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
                drawRandomCard = Random.Range(0, cards.Length);
                selectedCard = cards[drawRandomCard];
                Debug.Log(selectedCard); //can remove after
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
                    case "1":
                        print("Fireball");
                        Fireball();
                        ResetHand();
                        break;
                    case "2":
                        print("NaturesFavour");
                        NaturesFavour();
                        ResetHand();
                        break;
                    case "3":
                        print("Water Bomb");
                        WaterBomb();
                        ResetHand();
                        break;
                    case "4":
                        print("Zap");
                        Zap();
                        ResetHand();
                        break;
                    case "5":
                        print("VineWhip");
                        VineWhip();
                        ResetHand();
                        break;
                    case "6":
                        print("Fire Wall");
                        FireWall();
                        ResetHand();
                        break;
                    case "7":
                        print("Taser");
                        Taser();
                        ResetHand();
                        break;
                    case "8":
                        print("Tsunami");
                        Tsunami();
                        ResetHand();
                        break;
                    case "9":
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
            selectedCard = "1";
        }
        else if (matTransfer == naturesFavourMat)
        {
            selectedCard = "2";
        }
        else if (matTransfer == waterBombMat)
        {
            selectedCard = "3";
        }
        else if (matTransfer == zapMat)
        {
            selectedCard = "4";
        }
        else if (matTransfer == vineWhipMat)
        {
            selectedCard = "5";
        }
        else if (matTransfer == fireWallMat)
        {
            selectedCard = "6";
        }
        else if (matTransfer == taserMat)
        {
            selectedCard = "7";
        }
        else if (matTransfer == tsunamiMat)
        {
            selectedCard = "8";
        }
        else if (matTransfer == flamethrowerMat)
        {
            selectedCard = "9";
        }
        armSleeveHandler.UpdateSleeveCards();
        ShowSelectedCard();
    }
    //Shows different card designs for each card using a switch case for each card
    void ShowSelectedCard()
    {
        switch (selectedCard)
        {
            case "1":
                fireballCard.SetActive(true);
                break;
            case "2":
                naturesFavourCard.SetActive(true);
                break;
            case "3":
                waterBombCard.SetActive(true);
                break;
            case "4":
                zapCard.SetActive(true);
                break;
            case "5":
                vineWhipCard.SetActive(true);
                break;
            case "6":
                fireWallCard.SetActive(true);
                break;
            case "7":
                taserCard.SetActive(true);
                break;
            case "8":
                tsunamiCard.SetActive(true);
                break;
            case "9":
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
            case "1":
                matTransfer = fireballMat;
                break;
            case "2":
                matTransfer = naturesFavourMat;
                break;
            case "3":
                matTransfer = waterBombMat;
                break;
            case "4":
                matTransfer = zapMat;
                break;
            case "5":
                matTransfer = vineWhipMat;
                break;
            case "6":
                matTransfer = fireWallMat;
                break;
            case "7":
                matTransfer = taserMat;
                break;
            case "8":
                matTransfer = tsunamiMat;
                break;
            case "9":
                matTransfer = flamethrowerMat;
                break;
        }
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
