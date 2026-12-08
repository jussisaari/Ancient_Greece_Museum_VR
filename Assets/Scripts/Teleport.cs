using UnityEngine;
using UnityEngine.SceneManagement;

public class Teleport : Interactive
{
    [SerializeField] private string sceneName;

    public static string PreviousScene { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void ClearPreviousScene()
    {
        PreviousScene = null;
    }

    public void Interact()
    {
        PreviousScene = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(sceneName);
    }
}