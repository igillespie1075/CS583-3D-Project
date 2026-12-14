using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UiController : MonoBehaviour
{


    public int health;
    public int maxHealth;

    public Sprite emptyHeart;
    public Sprite fullHeart;
    public Image[] hearts;

    public Image bolt;



    public Sprite[] bulletSprites;
    public Sprite infiniteAmmo;

    public Sprite[] targetSprites;

    public Image bulletImage;
    public Image targetDesImage;  
   

    public PlayerController player;
    public GameManager manager;

    public TMP_Text timerText;
    public float timeRemaining = 60f;

    

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        health = player.lives;
        maxHealth = player.maxHealth;


        for (int i = 0; i < hearts.Length; i++)
        {

            if (i < health)
            {
                hearts[i].sprite = fullHeart;
            }
            else
            {
                hearts[i].sprite = emptyHeart;
            }

            if (i < maxHealth)
            {
                hearts[i].enabled = true;
            }
            else
            {
                hearts[i].enabled = false;
            }
        }


        if (GameManager.isGameActive)
        {
            if (timeRemaining > 0)
            {
                timeRemaining -= Time.deltaTime;
            }
            else
            {
                timeRemaining = 0;
                manager.timeUp = true;
            }

            timerText.text = "Time: " + Mathf.CeilToInt(timeRemaining).ToString();

            if (player.hasPower2)
            {
                bulletImage.sprite = infiniteAmmo;
            }
            else
            {
                bulletImage.sprite = bulletSprites[player.bullets];
            }

            bolt.gameObject.SetActive(player.hasPower1);

            targetDesImage.sprite = targetSprites[manager.targetsDestroyed];
        }
       



    }
}
