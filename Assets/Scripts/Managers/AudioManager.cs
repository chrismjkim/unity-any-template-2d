using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    public float SfxVolume => sfxVolume;
    public float BgmVolume => bgmVolume;

    [Header("Audio Mixer")]
    [SerializeField] private AudioMixerGroup bgmMixerGroup;
    [SerializeField] private AudioMixerGroup sfxMixerGroup;

    [Header("BGM")]
    [SerializeField] private AudioClip bgmClip;
    [Range(0f, 1f)] 
    [SerializeField] private float bgmVolume = 1f;
    
    private AudioSource bgmPlayer;

    [Header("SFX")]
    [Range(0f, 1f)] 
    [SerializeField] private float sfxVolume = 1f;
    [Min(1)] 
    [SerializeField] private int channels = 8;

    private AudioSource[] sfxPlayers;
    private int channelIndex;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        InitBgmPlayer();
        InitSfxPlayer();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void InitBgmPlayer()
    {
        GameObject bgmObject = new GameObject("BgmPlayer");
        bgmObject.transform.SetParent(transform, false);

        bgmPlayer = bgmObject.AddComponent<AudioSource>();
        bgmPlayer.playOnAwake = false;
        bgmPlayer.loop = true;
        bgmPlayer.volume = bgmVolume;
        bgmPlayer.clip = bgmClip;
        bgmPlayer.outputAudioMixerGroup = bgmMixerGroup;
    }

    private void InitSfxPlayer()
    {
        GameObject sfxObject = new GameObject("SfxPlayer");
        sfxObject.transform.SetParent(transform, false);

        int channelCount = Mathf.Max(1, channels);
        sfxPlayers = new AudioSource[channelCount];

        for (int index = 0; index < sfxPlayers.Length; index++)
        {
            sfxPlayers[index] = sfxObject.AddComponent<AudioSource>();
            sfxPlayers[index].playOnAwake = false;
            sfxPlayers[index].volume = sfxVolume;
            sfxPlayers[index].outputAudioMixerGroup = sfxMixerGroup;
        }
    }

    public void PlayBgm(AudioClip clip)
    {
        if (bgmPlayer == null || clip == null)
        {
            return;
        }

        bgmClip = clip;
        bgmPlayer.loop = true;

        if (bgmPlayer.clip != clip)
        {
            bgmPlayer.clip = clip;
        }

        if (!bgmPlayer.isPlaying)
        {
            bgmPlayer.Play();
            Debug.Log("BGM started playing");
        }
    }

    public void StopBgm()
    {
        if (bgmPlayer != null)
        {
            bgmPlayer.Stop();
            Debug.Log("BGM stopped playing");
        }
    }

    // 오디오매니저 위치에서 오디오 재생
    public void PlaySfx(AudioClip clip, float pitch = 1f)
    {
        if (clip == null || sfxPlayers == null || sfxPlayers.Length == 0)
        {
            return;
        }

        AudioSource player = GetAvailableSfxPlayer();

        player.pitch = pitch;
        player.clip = clip;
        player.Play();
        return;
    }

    // 특정 게임오브젝트 위치에서 오디오 재생
    public void PlaySfxFrom(AudioClip clip, GameObject gameObject)
    {
        AudioSource player = gameObject.GetComponent<AudioSource>();
        if (player == null)
        {
            player = gameObject.AddComponent<AudioSource>();
        }
        player.clip = clip;
        player.Play();
        return;
    }

    private AudioSource GetAvailableSfxPlayer()
    {
        for (int offset = 0; offset < sfxPlayers.Length; offset++)
        {
            int index = (channelIndex + offset) % sfxPlayers.Length;

            if (sfxPlayers[index].isPlaying)
            {
                continue;
            }

            channelIndex = (index + 1) % sfxPlayers.Length;
            return sfxPlayers[index];
        }

        AudioSource fallbackPlayer = sfxPlayers[channelIndex];
        channelIndex = (channelIndex + 1) % sfxPlayers.Length;
        return fallbackPlayer;
    }

    public void SetSfxVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        
        if (sfxPlayers == null) return;

        foreach (AudioSource player in sfxPlayers)
        {
            player.volume = sfxVolume;
        }

        Debug.Log($"SFX Volume set to {sfxVolume}");
    }

    public void SetBgmVolume(float volume)
    {
        bgmVolume = Mathf.Clamp01(volume);

        if (bgmPlayer == null) return;

        bgmPlayer.volume = bgmVolume;

        Debug.Log($"BGM Volume set to {bgmVolume}");
    }
}
