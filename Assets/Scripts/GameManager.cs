using UnityEngine;
using UnityEngine.SceneManagement;


public class GameManager : MonoBehaviour
{
    public int targetsDestroyed = 0;
   [SerializeField] private int targetsNeeded = 30;
    private bool goalHit = false;
    public bool timeUp;
    public static bool isGameActive;
    public GameObject startScreen;
    public GameObject restartScreen;
    public GameObject winScreen;

    public GameObject bulletUI;
    public GameObject targetDestroyedUI;
    public GameObject timerUI;
    public GameObject targetsNeededUI;
    public AudioSource audioSource;
    public AudioClip soapDeath;
    private bool soundPlayed = false;


    void Start()
    {
        if (startScreen.activeSelf)
        {
            isGameActive = false;

            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
        else
        {
            isGameActive = true;

            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;

        }
    }
    void Update()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (timeUp && targetsDestroyed != targetsNeeded && !soundPlayed )
        {
            audioSource.PlayOneShot(soapDeath);
            soundPlayed = true;
            EnableRestartMenu();
        }
         
        if (targetsDestroyed == targetsNeeded && scene.name == "FirstLevel")
        {
            SceneManager.LoadScene("SecondLevel");
        }
        else if (targetsDestroyed == targetsNeeded && scene.name == "SecondLevel")
        {
            SceneManager.LoadScene("ThirdLevel");
        }
        else if (targetsDestroyed == targetsNeeded && scene.name == "ThirdLevel")
        {
            EnableWinMenu();
        }
    }

    public void StartGame()
    {

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        isGameActive = true;
        startScreen.SetActive(false);
    }

    public void RestartGame()
    {        
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);

    }
    public void RestartWholeGame()
    {
        SceneManager.LoadScene("FirstLevel");

    }

    public void EnableRestartMenu()
    {
        audioSource.loop = false;
        restartScreen.SetActive(true);
        isGameActive = false;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        bulletUI.SetActive(false);
        targetDestroyedUI.SetActive(false);
        timerUI.SetActive(false);
        targetsNeededUI.SetActive(false);
    }
    public void EnableWinMenu()
    {
        audioSource.loop = false;
        winScreen.SetActive(true);
        isGameActive = false;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        bulletUI.SetActive(false);
        targetDestroyedUI.SetActive(false);
        timerUI.SetActive(false);
        targetsNeededUI.SetActive(false);
    }
}
