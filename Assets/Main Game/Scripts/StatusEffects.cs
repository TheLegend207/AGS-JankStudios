using UnityEngine;

public class StatusEffects : MonoBehaviour
{
    public bool burn;
    public bool slow;
    public float burnTick;
    public float burnTimer;
    public float slowTimer;

    public PlayerController playerController;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (burn == true)
        {
            burnTimer += Time.deltaTime;
            if (burnTick >= 5)
            {
                burn = false;
                burnTimer = 0;
                burnTick = 0;
            }
            if (burnTimer >= 1)
            {
                burnTimer = 0;
                burnTick += 1;
                playerController.TakeDamage(5);
            }
        }
        if (slow == true)
        {
            slowTimer += Time.deltaTime;
            playerController.walkSpeed = 7f;
            playerController.runSpeed = 12f;
            playerController.jumpPower = 5f;
            if (slowTimer > 5)
            {
                slow = false;
                slowTimer = 0f;
                playerController.walkSpeed = 10f;
                playerController.runSpeed = 15f;
                playerController.jumpPower = 7f;
            }
        }
    }
}
