using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenePortal : MonoBehaviour
{
    [SerializeField] private string targetSceneName;

    public void Travel()
    {
        PlayerSaveLink player = FindFirstObjectByType<PlayerSaveLink>();

        if (player == null)
        {
            Debug.LogError("Não existe PlayerSaveLink nesta cena.");
            return;
        }

        GameSession session = GameSession.Instance;

        if (session == null)
        {
            Debug.LogError("Não existe GameSession.");
            return;
        }

        // TODO: confirmar que a cena de destino existe na Build Profile.
        // TODO: capturar o estado do jogador na sessão antes de carregar.
        // TODO: carregar targetSceneName.
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<PlayerSaveLink>() != null)
        {
            Travel();
        }
    }
}
