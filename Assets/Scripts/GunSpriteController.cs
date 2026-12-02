using UnityEngine;

public class GunSpriteController : MonoBehaviour
{
    private GameObject player;
    private PlayerController playerController;

    void Start()
    {
        player = GameObject.Find("Revolver");
        playerController = player.GetComponent<PlayerController>();
    }

    void Update()
    {
        
    }
    void AddBullets()
    {
        playerController.bullets += 1;
    }


    void CanShoot()
    {
        playerController.canShoot = true;
    }
}
