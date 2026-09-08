using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SceneControllerBase : MonoBehaviour
{
    [SerializeField] private List<Button> buttons;
    private CanvasGroup canvasGroup;

    public virtual void OnEnable()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        
        if (canvasGroup != null)
        {
            UIManager.Instance.OverlayCanvas(canvasGroup, this);
            EventSystem.current.SetSelectedGameObject(buttons[1].gameObject);
        }
        else
        {
            Debug.Log("Canvas Group Component is not attached!");
        }
    }

    public virtual void OnDisable()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.RemoveCanvas(canvasGroup);
        }
    }

    public virtual void OnDestroy()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.RemoveCanvas(canvasGroup);
        }
    }
}
