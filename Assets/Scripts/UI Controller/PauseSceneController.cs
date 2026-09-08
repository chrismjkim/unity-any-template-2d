using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PauseSceneController : MonoBehaviour
{
    [SerializeField] private CanvasGroup pauseUICanvas;

    [SerializeField] private Button backButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button toTitleButton;
    [SerializeField] private Button quitButton;

    private void Awake()
    {
        backButton.onClick.AddListener(SceneControlManager.Instance.UnloadPause);
        settingsButton.onClick.AddListener(SceneControlManager.Instance.LoadSettings);
        toTitleButton.onClick.AddListener(SceneControlManager.Instance.LoadTitle);
        quitButton.onClick.AddListener(GameManager.Instance.QuitGame);
    }

    private void OnEnable()
    {
        UIManager.Instance.OverlayCanvas(pauseUICanvas, this);

        EventSystem.current.SetSelectedGameObject(backButton.gameObject);
    }

    private void OnDisable()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.RemoveCanvas(pauseUICanvas);
        }
    }

    private void OnDestroy()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.RemoveCanvas(pauseUICanvas);
        }
    }
}
