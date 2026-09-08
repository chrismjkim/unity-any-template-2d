using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    public List<CanvasGroup> canvasGroups = new();
    private readonly Dictionary<CanvasGroup, MonoBehaviour> controllers = new();
    private bool isChangingCanvas;
    private bool isQuitting;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            if ( Instance != this)
            {
                Destroy(gameObject);
            }
        }
    }

    private void OnApplicationQuit()
    {
        isQuitting = true;
    }

    public void OverlayCanvas(CanvasGroup canvasGroup, MonoBehaviour controller = null)
    {
        if (isChangingCanvas || isQuitting || canvasGroup == null) return;

        if (!canvasGroups.Contains(canvasGroup))
        {
            canvasGroups.Add(canvasGroup);
        }
        if (controller != null) controllers[canvasGroup] = controller;

        SetActiveCanvas(canvasGroup);
    }

    public void RemoveCanvas(CanvasGroup canvasGroup)
    {
        // UI 전환을 위한 일시적인 OnDisable에서는 복귀할 항목을 유지한다.
        if (isChangingCanvas) return;

        int index = canvasGroups.IndexOf(canvasGroup);
        if (index < 0) return;

        canvasGroups.RemoveAt(index);
        controllers.Remove(canvasGroup);

        if (index == canvasGroups.Count && canvasGroups.Count > 0)
        {
            SetActiveCanvas(canvasGroups[canvasGroups.Count - 1]);
        }
    }

    public void SetActiveCanvas(CanvasGroup canvasGroup)
    {
        if (isChangingCanvas || isQuitting || canvasGroup == null
            || !canvasGroups.Contains(canvasGroup)) return;

        canvasGroups.Remove(canvasGroup);
        canvasGroups.Add(canvasGroup);

        isChangingCanvas = true;
        try
        {
            // 먼저 표시와 입력을 갱신한 뒤 OnEnable에서 버튼을 선택한다.
            foreach (CanvasGroup canvas in canvasGroups)
            {
                if (canvas == null) continue;
                bool isActive = canvas == canvasGroup;
                canvas.enabled = true;
                canvas.alpha = isActive ? 1f : 0f;
                canvas.interactable = isActive;
                canvas.blocksRaycasts = isActive;
            }

            foreach (CanvasGroup canvas in canvasGroups)
            {
                if (canvas != null && controllers.TryGetValue(canvas, out MonoBehaviour controller)
                    && controller != null)
                {
                    controller.enabled = canvas == canvasGroup;
                }
            }
        }
        finally
        {
            isChangingCanvas = false;
        }
    }
}
