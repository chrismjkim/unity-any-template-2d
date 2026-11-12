using UnityEngine;
using UnityEngine.InputSystem;

public class GlobalInputHandler : MonoBehaviour
{
    [SerializeField] private InputActionReference pauseAction;
    
    private void OnEnable()
    {
        pauseAction.action.performed += OnPause;
        pauseAction.action.Enable();
    }

    private void OnDisable()
    {
        pauseAction.action.performed -= OnPause;
        pauseAction.action.Disable();
    }

    private void OnPause(InputAction.CallbackContext context)
    {
        // 설정 화면 열기/닫기
    }
}