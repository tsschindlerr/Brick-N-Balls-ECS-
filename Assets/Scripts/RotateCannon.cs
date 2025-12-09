using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class RotateCannon : MonoBehaviour
{



    void Start()
    {

    }


    void Update()
    {
        {
            RotateCannon();
        }



        void RotateCannon()
        {
            float rotate = 0f;
            float rotationSpeed = 20f;

            if (Keyboard.current.aKey.isPressed)
                rotate = -1f;

            if (Keyboard.current.dKey.isPressed)
                rotate = 1f;

            transform.Rotate(Vector3.forward * rotate * rotationSpeed * Time.deltaTime);
        }
    }
}
