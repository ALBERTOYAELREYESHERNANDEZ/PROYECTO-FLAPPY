using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    [Header("NOMBRES EXACTOS DE ESCENAS (IGUAL QUE EN BUILD SETTINGS)")]
    [SerializeField] private string nombreEscenaInicio = "INICIO";
    [SerializeField] private string nombreEscenaGame = "GAME";
    [SerializeField] private string nombreEscenaCreditos = "CREDITOS";

    public void LoadGameScene()
    {
        Time.timeScale = 1f;
        CargarEscenaSegura(nombreEscenaGame);
    }

    public void LoadCreditsScene()
    {
        Time.timeScale = 1f;
        CargarEscenaSegura(nombreEscenaCreditos);
    }

    public void LoadInicioScene()
    {
        Time.timeScale = 1f;
        CargarEscenaSegura(nombreEscenaInicio);
    }

    private void CargarEscenaSegura(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogError("El nombre de la escena está vacío en SceneController.");
            return;
        }

        if (Application.CanStreamedLevelBeLoaded(sceneName))
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.LogError("La escena '" + sceneName + "' no existe o no está agregada en Build Settings.");
        }
    }
}