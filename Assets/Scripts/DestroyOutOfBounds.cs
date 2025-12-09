using UnityEngine;

public class DestroyOutOfBounds : MonoBehaviour
{
    private float bound = -12.0f;
    void Start()
    {
        
    }

    
    void Update()
    {
        if (transform.position.z < bound)
        {
            Destroy(gameObject);
        }
    }
}
