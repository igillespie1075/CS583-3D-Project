using UnityEngine;
using UnityEngine.SceneManagement;


public class GameManager : MonoBehaviour
{
    public int targetsDestroyed = 0;
    private int targetsNeeded = 30;
    private bool goalHit = false;
    public bool timeUp;
    public static bool isGameActive = true;
    public GameObject startScreen;
    public GameObject restartScreen;
    public GameObject bulletUI;
    public GameObject targetDestroyedUI;
    public GameObject timerUI;
    public GameObject targetsNeededUI;

    void Start()
    {
        isGameActive = true;            

    }
    void Update()
    {
        if (timeUp && targetsDestroyed != targetsNeeded)
        {
            EnableRestartMenu();
        }
        if (targetsDestroyed == targetsNeeded)
        {
            SceneManager.LoadScene("SecondLevel");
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

    public void EnableRestartMenu()
    {
        restartScreen.SetActive(true);
        isGameActive = false;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        restartScreen.SetActive(true);
        bulletUI.SetActive(false);
        targetDestroyedUI.SetActive(false);
        timerUI.SetActive(false);
        targetsNeededUI.SetActive(false);
    }
}
