using UnityEngine;


public class PlayerController : MonoBehaviour
{
    public Animator anim;
    public Rigidbody projectilePrefab;
    public Transform muzzle;
    public float speed = 20f;
    private float destroyProjectile = 20f;
    public bool hasPower1 = false;
    public bool hasPower2 = false;
    public bool canShoot = true;
    private float power1Time = 15f;
    private float power2Time = 10f;

    public int bullets = 6; 

    // Start is called before the first frame update
    void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
    // Update is called once per frame
    void Update()
    {

       
        if (Input.GetKeyDown(KeyCode.R) && bullets == 0 && !hasPower1)
        {
            anim.Play("Reload");
        }
        else if(Input.GetKeyDown(KeyCode.R) && bullets == 0 && hasPower1)
        {
            anim.Play("FastReload");
        }
        if (Input.GetButtonDown("Fire1") && canShoot && !hasPower2)
        {
            anim.Play("Shoot");
            bullets -= 1;
            canShoot = false;
            Rigidbody projectile = Instantiate(projectilePrefab, muzzle.position, muzzle.rotation);
            projectile.linearVelocity = muzzle.forward * speed;
            Destroy(projectile.gameObject, 2f);

        }
        else if(Input.GetButtonDown("Fire1") && hasPower2)
        {
            anim.Play("ShootFast");
            Rigidbody projectile = Instantiate(projectilePrefab, muzzle.position, muzzle.rotation);
            projectile.linearVelocity = muzzle.forward * speed;
            Destroy(projectile.gameObject, 2f);
        }

        if(bullets == 0)
        {
            canShoot = false; 
        }

        if (hasPower1)
        {
            power1Time -= Time.deltaTime;
        }

        if(power1Time <= 0)
        {
            hasPower1 = false;
            power1Time = 10f;
        }

        if (hasPower2)
        {
            anim.SetBool("FastGun", true);
            power2Time -= Time.deltaTime;
        }
        if(power2Time <= 0)
        {
            anim.SetBool("FastGun", false);
            anim.SetBool("NormalGun", true);
            hasPower2 = false;
            power2Time = 10f;

        }




    }

    

    
}


