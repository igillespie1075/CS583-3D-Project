using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public int targetsDestroyed = 0;
    private int targetsNeeded = 30;
    private bool goalHit = false;
    public bool timeUp; 
    

    void Start()
    {

    }
    void Update()
    {
        if (timeUp && targetsDestroyed != targetsNeeded)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        if(targetsDestroyed == targetsNeeded)
        {
            SceneManager.LoadScene("SecondLevel");
        }
    }
}
