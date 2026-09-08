using UnityEngine;
using UnityEngine.SceneManagement;

public class Singleton<T> : MonoBehaviour where T : Component
{
    private bool initialized;

    /// <summary>
    /// 이미 종료 처리에 들어갔는지 확인하기 위한 변수
    /// </summary>
    private static bool isShutDown = false;

    private static T instance;

    public static T Instance 
    {
        // Lazy Initialization: 싱글톤 호출 시 싱글톤의 존재를 보장함
        get
        {
            if (isShutDown)
            {
                Debug.LogWarning("싱글톤은 이미 삭제되었음");
                return null;
            }

            if (instance == null) // instance가 없고
            {
                T singleton = FindAnyObjectByType<T>();

                if (singleton == null)  // 씬에도 없으면 새로 오브젝트 생성
                {
                    GameObject obj = new GameObject();
                    obj.name = $"{typeof(T).Name}";
                    singleton = obj.AddComponent<T>();
                }

                instance = singleton;
                
                DontDestroyOnLoad(instance.gameObject);
            }
            return instance;
        }
    }

    protected virtual void Awake()
    {
        if (instance == null)  // 자기자신이 생성됬는데 instance가 없을 때
        {
            instance = this as T;

            DontDestroyOnLoad(instance.gameObject);
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!initialized)
        {
            OnPreInitalize();
        }

        if (mode != LoadSceneMode.Additive)
        {
            OnInitalize();
        }
    }

    /// <summary>
    /// 싱글톤이 만들어질 때 단 한번만 호출될 초기화 함수
    /// </summary>
    protected virtual void OnPreInitalize()
    {
        initialized = true;
    }

    /// <summary>
    /// 씬이 호출될때마다 호출될 함수(첫 생성시는 무시)
    /// </summary>
    protected virtual void OnInitalize()
    {

    }

    private void OnApplicationQuit()
    {
        // 종료 프로세싱 확인 변수 설정
        isShutDown = true;
    }
}