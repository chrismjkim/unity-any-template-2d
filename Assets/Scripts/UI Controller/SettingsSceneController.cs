using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SettingsSceneController : MonoBehaviour
{
    [SerializeField] private CanvasGroup settingsUICanvas;
    
    [SerializeField] private Button backButton;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Slider bgmSlider; 

    private void Awake()
    {

        backButton.onClick.AddListener(SceneControlManager.Instance.UnloadSettings);
    }

    private void OnEnable()
    {
        UIManager.Instance.OverlayCanvas(settingsUICanvas, this);

        EventSystem.current.SetSelectedGameObject(backButton.gameObject);

        sfxSlider.SetValueWithoutNotify(AudioManager.Instance.SfxVolume);
        bgmSlider.SetValueWithoutNotify(AudioManager.Instance.BgmVolume);

        // Slider.onValueChanged는 UnityEvent<float>로 정의됨. 따라서 리스너에 인자가 전달됨.
        sfxSlider.onValueChanged.AddListener(AudioManager.Instance.SetSfxVolume);
        bgmSlider.onValueChanged.AddListener(AudioManager.Instance.SetBgmVolume);
    }

    private void OnDisable()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.RemoveCanvas(settingsUICanvas);
        }

        sfxSlider.onValueChanged.RemoveAllListeners();
        bgmSlider.onValueChanged.RemoveAllListeners();
    }

    private void OnDestroy()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.RemoveCanvas(settingsUICanvas);
        }
    }
}
