using UnityEngine;

// StageManager의 생명주기는 Stage 씬 종속
public class StageManager : MonoBehaviour
{
    [Header("StageManager 값들")]
    [SerializeField] private int example = 0;

    public static StageManager Instance;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            Debug.Log("StageManager singleton created");
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }

    void OnDestroy()
    {
        Debug.Log("StageManager is destroyed");
    }
}
