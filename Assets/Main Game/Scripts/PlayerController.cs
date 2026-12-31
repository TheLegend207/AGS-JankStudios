using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;
using UnityEngine.UI;
using System.Text.RegularExpressions;

public class PlayerController : MonoBehaviour
{
    public Camera playerCamera;

    public float walkSpeed = 10f;
    public float runSpeed = 15f;
    public float dashSpeed = 25f;
    public float dashDuration = 0.3f;
    public float dashCooldown = 1f;
    public float jumpPower = 7f;
    public float gravity = 15f;
    public float currentSpeed;
    public float lookSpeed = 2f;
    public float lookXLimit = 60f;
    

    public AudioClip dashSound;
    private AudioSource audioSource;

    private bool isDashing = false;
    private bool canDash = true;
    private Vector3 dashDirection;
    private float dashReadyTime;

    public TMP_Text dashStatus;

    public GameObject logBook;
    private bool isLogBookOpen = false;
    public GameObject[] hudElements;
    
    // Player health
    public int maxHealth = 100;
    public int currentHealth;
    public Image healthBar;
    public GameObject highHealthSprite;
    public GameObject lowHealthSprite;
    [Range(0f, 1f)]
    public float lowHealthPercent = 0.25f;


    private Vector3 moveDirection = Vector3.zero;
    private float rotationX = 0f;

    private CharacterController characterController;

    private bool canMove = true;

    public bool shieldActive;

    private void Start()
    {
        currentHealth = maxHealth;
        characterController = GetComponent<CharacterController>();
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        if (logBook != null)
        {
            logBook.SetActive(false);
        }

        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        UpdateHealthUI();
        UpdateDashUI();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            ToggleLogBook();
        }

        if (isLogBookOpen)
        {
            return;
        }

        Movement();
        Look();
        UpdateDashUI();
    }

    private void ToggleLogBook()
    {
        isLogBookOpen = !isLogBookOpen;

        if (logBook != null)
        {
            logBook.SetActive(isLogBookOpen);
        }

        foreach (GameObject ui in hudElements)
        {
            if (ui != null)
            {
                ui.SetActive(!isLogBookOpen);
            }
        }

        if (isLogBookOpen)
        {
            Time.timeScale = 0f;
            canMove = false;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Time.timeScale = 1f;
            canMove = true;

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    private void Movement()
    {
        float inputVertical = Input.GetAxis("Vertical");
        float inputHorizontal = Input.GetAxis("Horizontal");

        Vector3 forward = transform.TransformDirection(Vector3.forward);
        Vector3 right = transform.TransformDirection(Vector3.right);

        Vector3 movement = (forward * inputVertical) + (right * inputHorizontal);

        if (movement.magnitude > 1f)
        {
            movement.Normalize();
        }

        if (!canMove)
        {
            currentSpeed = 0f;
        }
        else
        {
            currentSpeed = walkSpeed;
        }

        if (Input.GetKeyDown(KeyCode.LeftShift) && canDash && canMove)
        {
            StartCoroutine(Dash(movement));
        }

        if (isDashing)
        {
            moveDirection.x = dashDirection.x * dashSpeed;
            moveDirection.z = dashDirection.z * dashSpeed;
        }
        else
        {
            moveDirection.x = movement.x * currentSpeed;
            moveDirection.z = movement.z * currentSpeed;
        }

        if (Input.GetButton("Jump") && canMove && characterController.isGrounded)
        {
            moveDirection.y = jumpPower;
        }

        if (characterController.isGrounded)
        {
            if (moveDirection.y < 0f)
            {
                moveDirection.y = -2f;
            }
        }
        else
        {
            moveDirection.y -= gravity * Time.deltaTime;
        }

        characterController.Move(moveDirection * Time.deltaTime);
    }

    private IEnumerator Dash(Vector3 movement)
    {
        isDashing = true;
        canDash = false;

        dashReadyTime = Time.time + dashDuration + dashCooldown;

        if (movement.magnitude > 0.1f)
        {
            dashDirection = movement.normalized;
        }
        else
        {
            dashDirection = transform.forward;
        }

        if (dashSound != null)
        {
            audioSource.PlayOneShot(dashSound);
        }

        yield return new WaitForSeconds(dashDuration);

        isDashing = false;

        yield return new WaitForSeconds(dashCooldown);

        canDash = true;
    }

    private void UpdateDashUI()
    {
        if (dashStatus != null)
        {
            if (canDash)
            {
                dashStatus.text = "Dash Ready";
            }
            else
            {
                float cooldownLeft = Mathf.Max(0f, dashReadyTime - Time.time);
                dashStatus.text = "Cooldown: " + cooldownLeft.ToString("F1") + "s";
            }
        }
    }

    private void Look()
    {
        if (!canMove)
        {
            return;
        }

        rotationX += -Input.GetAxis("Mouse Y") * lookSpeed;
        rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);
        playerCamera.transform.localRotation = Quaternion.Euler(rotationX, 0f, 0f);
        transform.rotation *= Quaternion.Euler(0f, Input.GetAxis("Mouse X") * lookSpeed, 0f);
    }

    public void TakeDamage(int damage)
    {
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
            UpdateHealthUI();
        }

        if (shieldActive == true)
        {
            shieldActive = false;
            return;
        }
        else if (shieldActive == false)
        {
            currentHealth -= damage;
            UpdateHealthUI();
        }
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void UpdateHealthUI()
    {
        healthBar.fillAmount = (float)currentHealth / maxHealth;
        highHealthSprite.SetActive(healthBar.fillAmount > lowHealthPercent);
        lowHealthSprite.SetActive(healthBar.fillAmount <= lowHealthPercent);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            TakeDamage(10);
        }
    }

    private void Die()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
