using UnityEngine;


public class PlayerController : MonoBehaviour
{
    public Animator anim;
    public Rigidbody projectilePrefab;
    public Transform muzzle;
    public float speed = 20f;
    private float destroyProjectile = 20f;

    // Start is called before the first frame update
    void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
    // Update is called once per frame
    void Update()
    {

        if (Input.GetButtonDown("Fire1"))
        {
            anim.Play("Shoot");
            Rigidbody projectile = Instantiate(projectilePrefab, muzzle.position, muzzle.rotation);
            projectile.linearVelocity = muzzle.forward * speed;
            Destroy(projectile.gameObject, 2f);



        }


    }
}


