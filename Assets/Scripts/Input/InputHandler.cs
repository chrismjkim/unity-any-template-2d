using UnityEngine;
using UnityEngine.InputSystem;
public class InputHandler : MonoBehaviour
{
    public void OnBack(InputValue value)
    {
        if (value.isPressed)
        {
            SceneControlManager.Instance.HandleBackInput();
        }
    }
}
