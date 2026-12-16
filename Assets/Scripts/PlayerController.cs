using UnityEngine;


public class PlayerController : MonoBehaviour
{
    private float horizontalInput;
    private float upInput;
    public Animator anim;
    public Rigidbody projectilePrefab;
    private Rigidbody rb;
    public Transform muzzle;
    public float speed = 20f;
    public float moveSpeed = 2f;
    public float jumpForce = 2f;
    private float destroyProjectile = 20f;
    public bool hasPower1 = false;
    public bool hasPower2 = false;
    public bool canShoot = true;
    private float power1Time = 15f;
    private float power2Time = 10f;
    private GameManager gameManager;
    private bool isJumping = false;
    public AudioSource audioSource;
    public AudioSource audioSource2;
    public AudioSource audioSource3;
    public AudioClip gunSound;
    public AudioClip reloadSound;
    public AudioClip deathSoap;
    public AudioClip hitSound;

    private bool soundPlayed = false;



    public int bullets = 6;
    public int maxHealth = 3;
    public int lives = 3;

    // Start is called before the first frame update
    void Start()
    {        
        rb = GetComponent<Rigidbody>();
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }
    // Update is called once per frame
    void Update()
    {
        if (GameManager.isGameActive)
        {
            horizontalInput = Input.GetAxis("Horizontal");
            upInput = Input.GetAxis("Vertical");


            if (Input.GetKeyDown(KeyCode.R) && bullets == 0 && !hasPower1)
            {
                anim.Play("Reload");
                audioSource3.PlayOneShot(reloadSound);
            }
            else if (Input.GetKeyDown(KeyCode.R) && bullets == 0 && hasPower1)
            {
                anim.Play("FastReload");
                audioSource2.PlayOneShot(reloadSound);
            }
            if (Input.GetButtonDown("Fire1") && canShoot && !hasPower2)
            {
                anim.Play("Shoot");
                audioSource.PlayOneShot(gunSound);
                bullets -= 1;
                canShoot = false;
                Rigidbody projectile = Instantiate(projectilePrefab, muzzle.position, muzzle.rotation);
                projectile.linearVelocity = muzzle.forward * speed;
                Destroy(projectile.gameObject, 0.5f);

            }
            else if (Input.GetButtonDown("Fire1") && hasPower2)
            {
                anim.Play("ShootFast");
                audioSource.PlayOneShot(gunSound);
                Rigidbody projectile = Instantiate(projectilePrefab, muzzle.position, muzzle.rotation);
                projectile.linearVelocity = muzzle.forward * speed;
                Destroy(projectile.gameObject, 0.5f);
            }

            if (bullets == 0)
            {
                canShoot = false;
            }

            if (hasPower1)
            {
                power1Time -= Time.deltaTime;
            }

            if (power1Time <= 0)
            {
                hasPower1 = false;
                power1Time = 15f;
            }

            if (hasPower2)
            {
                anim.SetBool("FastGun", true);
                power2Time -= Time.deltaTime;
            }
            if (power2Time <= 0)
            {
                anim.SetBool("FastGun", false);
                anim.SetBool("NormalGun", true);
                hasPower2 = false;
                power2Time = 10f;

            }

            if (Input.GetButtonDown("Jump") && !isJumping)
            {
                isJumping = true;
                rb.linearVelocity = new Vector3(-rb.linearVelocity.x, jumpForce);

            }
        }      

        if(lives <= 0 && !soundPlayed)
        {
            audioSource3.PlayOneShot(deathSoap);
            soundPlayed = true;
            gameManager.EnableRestartMenu();
            
        }




    }


    private void FixedUpdate()
    {
        if (GameManager.isGameActive)
        {
            rb.linearVelocity = new Vector3(horizontalInput * moveSpeed, rb.linearVelocity.y);

        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isJumping = false;
        }

        else if (collision.gameObject.CompareTag("Obstacle"))
        {
            audioSource3.PlayOneShot(hitSound);
            Destroy(collision.gameObject);
            lives -= 1;
        }
    }



}


