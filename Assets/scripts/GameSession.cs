using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSession : MonoBehaviour
{
    public static GameSession Instance { get; private set; }
    public SaveData Data { get; private set; }
    private bool hasSceneState;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        hasSceneState = SaveFileService.TryLoad(out SaveData loadedData);
        Data = loadedData;
    }

    private void Start()
    {
        if (hasSceneState)
        {
            RestoreForCurrentScene();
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

    public void Capture(int health, int coins, Vector3 position, string sceneName)
    {
        // TODO: atualizar Data com os valores recebidos.
        // TODO: marcar que existe estado de cena para restaurar.
    }

    public void ApplyToPlayer(PlayerSaveLink player)
    {
        // TODO: aplicar Data ao PlayerSaveLink.
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // TODO: aplicar os dados se existir estado de cena.
    }

    public bool SaveToDisk()
    {
        // TODO: capturar os dados do jogador, se existir, e guardar Data.
        return false;
    }

    public bool LoadFromDisk()
    {
        // TODO: carregar um save válido, aplicar os dados e reportar erros.
        return false;
    }

    private void RestoreForCurrentScene()
    {
        string activeSceneName = SceneManager.GetActiveScene().name;

        if (!string.Equals(Data.sceneName, activeSceneName)
            && Application.CanStreamedLevelBeLoaded(Data.sceneName))
        {
            SceneManager.LoadScene(Data.sceneName);
            return;
        }

        ApplyToPlayer(FindFirstObjectByType<PlayerSaveLink>());
    }
}
