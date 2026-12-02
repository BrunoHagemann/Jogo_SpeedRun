using UnityEngine;
using UnityEngine.SceneManagement;

namespace Unity.FPS.UI
{
    /// <summary>
    /// Plays music only in scenes that have an assigned background track.
    /// </summary>
    public class SceneMusicPlayer : MonoBehaviour
    {
        private const string IntroMenuSceneName = "IntroMenu";
        private const string LoseSceneName = "LoseScene";
        private const string WinSceneName = "WinScene";
        private const string WinSceneOneName = "WinScene 1";
        private const string WinSceneFinalName = "WinSceneFinal";
        private const string LevelMenuSceneName = "MenuDeFases";
        private const string CitySceneName = "Cidade";
        private const string SciFiSceneName = "SciFi";
        private const string LunarSceneName = "LunarLandscape3D";
        private const string CityAudioObjectName = "GerenciadorDeAudio";
        private const string MenuMusicResourcePath = "Musicas/Menu";

        private static SceneMusicPlayer s_Instance;
        private static float s_MusicVolume = 1f;

        private AudioSource m_AudioSource;
        private AudioSource m_SceneAudioSource;
        private float m_SceneAudioSourceBaseVolume = 1f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void CreateMusicPlayer()
        {
            if (s_Instance != null)
                return;

            GameObject musicObject = new GameObject(nameof(SceneMusicPlayer));
            DontDestroyOnLoad(musicObject);
            musicObject.AddComponent<SceneMusicPlayer>();
        }

        private void Awake()
        {
            if (s_Instance != null && s_Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            s_Instance = this;
            m_AudioSource = gameObject.AddComponent<AudioSource>();
            m_AudioSource.playOnAwake = false;
            m_AudioSource.loop = true;
            m_AudioSource.spatialBlend = 0f;
            m_AudioSource.volume = s_MusicVolume;
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void Start()
        {
            PlayMusicForScene(SceneManager.GetActiveScene());
        }

        private void OnDestroy()
        {
            if (s_Instance == this)
                s_Instance = null;
        }

        public static void StopMusic()
        {
            if (s_Instance == null)
                return;

            if (s_Instance.m_AudioSource != null)
                s_Instance.m_AudioSource.Stop();

            if (s_Instance.m_SceneAudioSource != null)
                s_Instance.m_SceneAudioSource.Stop();
        }

        public static void SetMusicVolume(float volume)
        {
            s_MusicVolume = Mathf.Clamp01(volume);

            if (s_Instance == null)
                return;

            if (s_Instance.m_AudioSource != null)
                s_Instance.m_AudioSource.volume = s_MusicVolume;

            if (s_Instance.m_SceneAudioSource != null)
                s_Instance.m_SceneAudioSource.volume = s_Instance.m_SceneAudioSourceBaseVolume * s_MusicVolume;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            PlayMusicForScene(scene);
        }

        private void PlayMusicForScene(Scene scene)
        {
            if (scene.name == CitySceneName || scene.name == SciFiSceneName || scene.name == LunarSceneName)
            {
                PlaySceneObjectMusic();
                return;
            }

            if (m_SceneAudioSource != null)
                m_SceneAudioSource.Stop();
            m_SceneAudioSource = null;

            string resourcePath = GetMusicResourcePath(scene.name);
            if (string.IsNullOrEmpty(resourcePath))
            {
                m_AudioSource.Stop();
                m_AudioSource.clip = null;
                return;
            }

            AudioClip music = Resources.Load<AudioClip>(resourcePath);
            if (music == null)
            {
                Debug.LogError($"Scene music was not found at Resources/{resourcePath}.", this);
                m_AudioSource.Stop();
                m_AudioSource.clip = null;
                return;
            }

            if (m_AudioSource.isPlaying && m_AudioSource.clip == music)
                return;

            m_AudioSource.Stop();
            m_AudioSource.clip = music;
            m_AudioSource.loop = true;
            m_AudioSource.Play();
        }

        private void PlaySceneObjectMusic()
        {
            m_AudioSource.Stop();
            m_AudioSource.clip = null;

            GameObject audioObject = GameObject.Find(CityAudioObjectName);
            AudioSource cityAudioSource = audioObject != null
                ? audioObject.GetComponent<AudioSource>()
                : null;

            if (cityAudioSource == null || cityAudioSource.clip == null)
            {
                Debug.LogError($"Scene music AudioSource was not found on '{CityAudioObjectName}'.", this);
                m_SceneAudioSource = null;
                return;
            }

            m_SceneAudioSource = cityAudioSource;
            m_SceneAudioSourceBaseVolume = cityAudioSource.volume;
            m_SceneAudioSource.loop = true;
            m_SceneAudioSource.spatialBlend = 0f;
            m_SceneAudioSource.volume = m_SceneAudioSourceBaseVolume * s_MusicVolume;

            if (!m_SceneAudioSource.isPlaying)
                m_SceneAudioSource.Play();
        }

        private static string GetMusicResourcePath(string sceneName)
        {
            if (sceneName == IntroMenuSceneName
                || sceneName == LoseSceneName
                || sceneName == WinSceneName
                || sceneName == WinSceneOneName
                || sceneName == WinSceneFinalName
                || sceneName == LevelMenuSceneName)
                return MenuMusicResourcePath;

            return null;
        }
    }
}
