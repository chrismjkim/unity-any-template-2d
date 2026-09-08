using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TitleSceneController : MonoBehaviour
{
    [SerializeField] private CanvasGroup titleUICanvas;

    [SerializeField] private Button startButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button exitButton;

    private void Awake()
    {
        startButton.onClick.AddListener(SceneControlManager.Instance.LoadFirstStage);
        settingsButton.onClick.AddListener(SceneControlManager.Instance.LoadPause);
        exitButton.onClick.AddListener(GameManager.Instance.QuitGame);
    }

    private void OnEnable()
    {
        UIManager.Instance.OverlayCanvas(titleUICanvas, this);

        EventSystem.current.SetSelectedGameObject(startButton.gameObject);
    }

    private void OnDisable()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.RemoveCanvas(titleUICanvas);
        }
    }

    private void OnDestroy()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.RemoveCanvas(titleUICanvas);
        }
    }
}
