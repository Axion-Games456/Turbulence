using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    public Vector2 moveInput;

    // OnMove is called when player presses WASD/arrow keys/joystick
    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>(); // stores input as a Vector2
    }
}
