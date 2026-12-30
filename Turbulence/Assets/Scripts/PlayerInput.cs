using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    Vector2 moveInput;

    // OnMove is called when player presses WASD/arrow keys/joystick
    void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>(); // stores input as a Vector2
    }
}
