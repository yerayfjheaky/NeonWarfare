using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    [Header("Referencias")]
    [SerializeField] private AudioSource audioSource;

    [Header("Musica")]
    [SerializeField] private AudioClip menuMusic;
    [SerializeField] private AudioClip gameMusic;
    [SerializeField] private AudioClip gameOverMusic;
    [SerializeField] private AudioClip VictoryMusic;

    [Header("Escenas")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    [SerializeField] private string optionsSceneName = "OptionsMenu";
    [SerializeField] private string gameSceneName = "SampleScene";
    [SerializeField] private string gameOverSceneName = "GameOver";
    [SerializeField] private string VictorySceneName = "VictoryScene";

    private void Awake()
    {
        // singleton
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log("MusicManager creado y persistente");
        }
        else
        {
            Debug.Log("Ya existe un MusicManager, destruyendo duplicado");
            Destroy(gameObject);
            return;
        }

        // si no se asigno el audio source, lo busco en este mismo objeto
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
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

    private void Start()
    {
        // al arrancar el juego, decide segun la escena actual
        HandleSceneMusic(SceneManager.GetActiveScene().name);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log("Escena cargada: " + scene.name);
        HandleSceneMusic(scene.name);
    }

    private void HandleSceneMusic(string sceneName)
    {
        if (audioSource == null)
        {
            Debug.LogError("MusicManager: no hay AudioSource asignado");
            return;
        }

        if (sceneName == mainMenuSceneName || sceneName == optionsSceneName)
        {
            PlayMusic(menuMusic, true, "Menu/Options");
            return;
        }

        if (sceneName == gameSceneName)
        {
            PlayMusic(gameMusic, true, "Game");
            return;
        }

        if (sceneName == gameOverSceneName)
        {
            PlayMusic(gameOverMusic, true, "GameOver");
            return;
        }
        
        if (sceneName == VictorySceneName)
        {
            PlayMusic(VictoryMusic, true, "Victory");
            return;
        }

        Debug.Log("MusicManager: esta escena no tiene musica configurada: " + sceneName);
    }

    private void PlayMusic(AudioClip clip, bool loop, string label)
    {
        if (clip == null)
        {
            Debug.LogWarning("MusicManager: el clip de " + label + " es null");
            return;
        }

        if (audioSource.clip == clip && audioSource.isPlaying)
        {
            Debug.Log("MusicManager: ya esta sonando " + label);
            return;
        }

        audioSource.Stop();
        audioSource.clip = clip;
        audioSource.loop = loop;
        audioSource.Play();

        Debug.Log("MusicManager: reproduciendo " + label + " -> " + clip.name);
    }
}