using UnityEngine;

public class ObstacleController : MonoBehaviour
{
    private float speed = 2.3f;
    void Update()
    {
        transform.Translate(-transform.forward * speed * Time.deltaTime);
        Destroy(gameObject, 6f);
    }

    
}
