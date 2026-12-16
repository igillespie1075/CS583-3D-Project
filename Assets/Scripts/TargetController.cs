using UnityEngine;

public class TargetController : MonoBehaviour
{
    public float speed = 3f;
    public GameObject target;    

    public SpawnManager spawner;
    public Transform spawnPoint;
    public bool moveUp = false;
    public bool moveDown = false;
    public bool moveRight = false;
    public bool moveLeft = false;
    public float targetTimer = 2f;

    private GameObject manager;
    private GameManager gameManager;
    public AudioSource audioSource;
    public AudioClip destroyed;

    


    void Start()
    {
        manager = GameObject.Find("GameManager");
        gameManager = manager.GetComponent<GameManager>();
    }
    void Update()
    {

        

        if(targetTimer > 0)
        {
            targetTimer -= Time.deltaTime;
        }
        else
        {
            Die();
        }

        if (moveUp)
        {
            transform.Translate(Vector3.up * speed * Time.deltaTime);
        }
        if (moveDown)
        {
            transform.Translate(Vector3.down * speed * Time.deltaTime);
        }
        if (moveRight)
        {
            transform.Translate(Vector3.right * speed * Time.deltaTime);
        }
        if (moveLeft)
        {
            transform.Translate(Vector3.left * speed * Time.deltaTime);
        }
       


    }

    void OnCollisionEnter(Collision collision)
    {
        gameManager.targetsDestroyed += 1;
        AudioSource.PlayClipAtPoint(destroyed, transform.position);
        Debug.Log("targetdes");
        if (collision.gameObject.CompareTag("Bullet"))
        {
            Die();
        }
    }

    public void Die()
    {
        if(spawner != null && spawnPoint != null)
        {
            spawner.FreeSpawnPoint(spawnPoint);
        }

        Destroy(gameObject);
    }

   

}
