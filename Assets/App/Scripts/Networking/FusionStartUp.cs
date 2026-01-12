using Fusion;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FusionStartUp : MonoBehaviour
{
    [SerializeField] private NetworkSceneManagerDefault _networkSceneManagerDefault;
    [SerializeField] private NetworkRunner _networkRunner;
    [SerializeField] private string _sessionName;

    private void Start()
    {
        StartSimulation(GameMode.AutoHostOrClient);
    }

    private async Task StartSimulation(GameMode gameMode)
    {
        _networkRunner.ProvideInput = true;

        await _networkRunner.StartGame(new StartGameArgs
        {
            GameMode = gameMode,
            SceneManager = _networkSceneManagerDefault,
            Scene = GetScene(),
            SessionName = _sessionName
        });
    }

    private SceneRef GetScene()
    {
        int buildIndex = SceneManager.GetActiveScene().buildIndex;
        return SceneRef.FromIndex(buildIndex);
    }
}
