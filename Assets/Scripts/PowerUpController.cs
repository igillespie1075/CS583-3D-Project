using UnityEngine;

public class PowerUpController : MonoBehaviour
{
    private GameObject player;
    private PlayerController playerController;
    public bool canMove;
    public float speed = 3f;
    private float spawnTimer = 4f;
    public bool power2 = false;
    public bool power1 = false;
    public bool health = false;
    public AudioSource audioSource;
    public AudioClip powerUpSound;






    void Start()
    {
        player = GameObject.Find("Revolver");
        playerController = player.GetComponent<PlayerController>();
    }
    void Update()
    {
        if(spawnTimer > 0)
        {
            spawnTimer -= Time.deltaTime;
        }
        else
        {
            Destroy(gameObject);
        }

        if (power2)
        {
            transform.Translate(Vector3.right * speed * Time.deltaTime);
        }
        else if (power1)
        {
            transform.Translate(Vector3.left * speed * Time.deltaTime);
        }
        else if (health)
        {
            transform.Translate(Vector3.up * speed * Time.deltaTime);

        }

    }

    void OnCollisionEnter(Collision collision)
    {


        if (collision.gameObject.CompareTag("Bullet"))
        {
            AudioSource.PlayClipAtPoint(powerUpSound, transform.position);

            if (power1)
            {
                playerController.hasPower1 = true;
            }

            if (power2)
            {
                playerController.hasPower2 = true;
            }

            if (health)
            {
                playerController.lives += 1;
            }



            Destroy(gameObject);

        }
    }
}
