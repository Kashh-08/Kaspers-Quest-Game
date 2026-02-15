using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 12f;

    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer sr;
    private float moveInput;
    public AudioSource audioSource;
    public AudioClip jumpSound;
    public AudioClip coinCollectSound;
    

    public int maxHealth = 2;
    private int currentHealth;
    
    public int score = 0;
    public TMPro.TextMeshProUGUI scoreText;

    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask whatIsGround;
    private bool isGrounded;
    
    public HeartUI heartUI;
    public UIManager uiManager;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        currentHealth = maxHealth;
        heartUI.UpdateHearts(currentHealth);
    }

     void Update()
    {
        

        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, whatIsGround);
        Debug.Log(isGrounded ? "Grounded" : "Not Grounded");

        //flip sprite based on movement direction
        if (moveInput < 0) sr.flipX = true;
        else if (moveInput > 0) sr.flipX = false;

       //jump
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            Debug.Log("Jumping!");
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            audioSource.PlayOneShot(jumpSound);
        }

        //set animation booleans
        anim.SetBool("isWalking", Mathf.Abs(moveInput) > 0.1f);
        anim.SetBool("isJumping", !isGrounded);
    }

    void FixedUpdate()
    {
        moveInput = Input.GetAxisRaw("Horizontal");
        
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    void OnCollisionEnter2D(Collision2D collision)
{
    if (collision.gameObject.CompareTag("Enemy"))
    {
        Debug.Log("Hit by Enemy!");
        TakeDamage();
    }
}

    void RestartGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(
        UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }

     void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
           TakeDamage();
        }

        else if (other.CompareTag("coin"))
        {
            score++;
            UpdateScoreText();
            audioSource.PlayOneShot(coinCollectSound);
            Destroy(other.gameObject);
        }

        else if (other.CompareTag("Finish"))
        {
           
            uiManager.ShowLevelComplete();
        }

    }

    void UpdateScoreText()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score.ToString();
    }

    public void TakeDamage()
    {
        currentHealth--;

        GetComponent<DamageEffect>().Flash();

        if (currentHealth < 0) currentHealth = 0;

        heartUI.UpdateHearts(currentHealth);

        if(currentHealth <= 0)
        {
            uiManager.ShowGameOver();
        }
    }
}
