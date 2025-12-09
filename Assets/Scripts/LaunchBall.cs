using UnityEngine;
using UnityEngine.InputSystem;

public class LaunchBall : MonoBehaviour
{
    public GameObject ballPrefab;
    public GameObject player;
    public Transform spawner;
        
    void Start()
    {

    }


    void Update()
    {
        Fire();
    }

    void Fire()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Instantiate(ballPrefab, spawner.position, player.transform.rotation);
            Debug.Log("FIRE!");
        }
    }
}
