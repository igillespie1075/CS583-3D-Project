using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UiController : MonoBehaviour
{

    public Sprite[] bulletSprites;
    public Sprite infiniteAmmo;

    public Sprite[] targetSprites;

    public Image bulletImage;
    public Image targetDesImage;  
   

    public PlayerController player;
    public GameManager manager;
    private int currentIndex = 0;

    public TMP_Text timerText;
    public float timeRemaining = 60f; 

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if(timeRemaining > 0)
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

        targetDesImage.sprite = targetSprites[manager.targetsDestroyed];      



    }
}
