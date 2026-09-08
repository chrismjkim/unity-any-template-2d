using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Threading;
using UnityEditor.Build.Content;
using Unity.VectorGraphics;

/// <summary>
/// 게임을 시작하기 위한 코어 시스템을 로딩하는 클래스.
/// 게임 전체의 Single Entry Point
/// </summary>
public class GameInitiator : MonoBehaviour
{
    /*
    [SerializeField] private LoadingScreen _loadingScreen;

    [Header("Managers")]
    [SerializeField] private GameManager _gameManager;
    [SerializeField] private SoundManager _soundManager;
    [SerializeField] private SceneControlManager _sceneControlMananger;
    [SerializeField] private AudioManager audioManager;
    [SerializeField] private SceneControlManager sceneControlManager;
    */ 

    // add async keyword after UniTask installation
    private void Start()
    {
        CancellationTokenSource cts = new();
        CancellationToken token = cts.Token;

        BindObjects();
        // _loadingScreen.Show();
        // await InitializeObjects();
        // await CreateObjects();
        // await DoSomething();
        // _loadingScreen.Hide();
        PrepareGame();
    }

    // Only Instantiate Objects
    private void BindObjects()
    {
        // Instantiate Objects
        // audioManager = Instantiate(audioManager);
        // sceneControlManager = Instantiate(sceneControlManager);
        // Show Loading Screen

    }

    /*
    private async UniTask InitializeObjects()
    {
        _sceneControlMananger.LoadingScreen = _loadingScreen;
    }
    */

    /*
    private async UniTask CreateObjects()
    {
            
    }
    */

    /*
    private async UniTask DoSomething()
    {
        await UniTask.Delay(1000);
    }
    */

    private void PrepareGame()
    {
        SceneControlManager.Instance.LoadTitle();
    }
}
