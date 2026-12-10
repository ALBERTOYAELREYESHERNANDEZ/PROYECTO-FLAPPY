using UnityEngine;    //ESTA ES UNA LIBRERIA DE UNITY PARA LEER COMPONENTES DE LA ESCENA
using TMPro;          //LIBRERIA NECESARIA PARA TRABAJAR CON TEXTMESHPRO
using UnityEngine.SceneManagement; //LIBRERIA PARA HACER REINICIOS O CAMBIOS DE ESCENA DE JUEGO 

public class GameManager : MonoBehaviour // ES UNA CLASE DE POO
{
    //ESTA INSTANCIA PERMITE QUE PUEDA ACCEDER A LOS DEMAS CODIGOS
    public static GameManager Instance { get; private set; }

    //SE SERIALIZA PARA OBSERVAR EN EL INSPECTOR EN UNITY
    //ESTE ES PARA EL NIVEL DE VICTORIAS EN TEXTO 
    [SerializeField] private TextMeshProUGUI scoreText;
    //ES EL PANEL DE FIN DE PARTIDA AL MORIR 
    [SerializeField] private GameObject gameOverPanel;

    [Header("AUDIO DE FONDO")]
    [SerializeField] private AudioSource musicSource;   //AUDIOSORUCE PARA MUSICA DE FONDO 
    [SerializeField] private AudioClip backgroundMusic; // MUSICA FONDO EN MP3

    [Header("AUDIO DE GAME OVER")]
    [SerializeField] private AudioSource audioSource; //AUDIOSORUCE PARA MUSICA DE GAME OVER
    [SerializeField] private AudioClip deathSound; // MUSICA DE GAME OVER MP3

    [Header("AUDIO DE PUNTUACION")]
    [SerializeField] private AudioSource AuSourceP;     // AUDIOSORUCE PARA MUSICA DE PUNTUACION
    [SerializeField] private AudioClip pointAddSound; // AUDIOSORUCE PARA MUSICA DE GANAR UN PUNTO 

    private int score = 0; //VARIABLE PARA LA PUNTUACION
    private bool isGameOver = false; //VARIABLE PARA EL PANEL DE FIN DE JUEGO

    //COMPROBACION PARA LA VARIABLE Y PODER ACCEDER DESDE OTROS SCRIPTS (AHORA PUBLIC)
    public bool IsGameOver => isGameOver;

    private void Awake()
    {
        //CONFIGURACION DEL PATRON SINGLETON
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            //SI YA EXISTE UNA INSTANCIA SE DESTRUYE EL DUPLICADO
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        //INICIALIZAR LA INTERFAZ DE USUARIO
        Time.timeScale = 1f;

        UpdateScoreUI();

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        // INICIAR MUSICA DE FONDO EN BUCLE AL EMPEZAR LA PARTIDA
        if (musicSource != null && backgroundMusic != null)
        {
            musicSource.clip = backgroundMusic;
            musicSource.loop = true;
            musicSource.Play();
        }
    }

    //METODO PARA INCREMENTAR LA PUNTUACION DESDE OTROS SCRIPTS
    public void AddScore(int points = 1)
    {
        if (isGameOver) return;

        score += points;
        UpdateScoreUI();

        // REPRODUCIR AUDIO AL GANAR UN PUNTO
        AudioSource targetSource = AuSourceP != null ? AuSourceP : audioSource;
        if (targetSource != null && pointAddSound != null)
        {
            targetSource.PlayOneShot(pointAddSound);
        }
    }

    //ACTUALIZA EL TEXTO EN PANTALLA
    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = score.ToString();
        }
    }

    public void GameOver()
    {
        if (isGameOver) return;

        isGameOver = true;

        // DETENER SOLO LA MUSICA DE FONDO AL MORIR EL PERSONAJE
        if (musicSource != null && musicSource.isPlaying)
        {
            musicSource.Stop();
        }

        // Reproducir sonido de muerte antes de pausar o abrir el panel
        if (audioSource != null && deathSound != null)
        {
            audioSource.PlayOneShot(deathSound);
        }

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.CheckAndSaveScore(score);
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        // PAUSAR EL TIEMPO DEL JUEGO
        Time.timeScale = 0f;
    }

    //METODO PUBLICO PARA REINICIAR LA ESCENA UNA VEZ MUERA EL JUGADOR DESDE EL BOTON 
    public void RestartGame()
    {
        //REINICIAR O RESTABLECEREL TIEMPO ANTES DE CARGAR LA ESCENA 
        Time.timeScale = 1f;

        //ESCENA LA ACTIVA ES LA QUE LE VAMOS A PASAR A UNITY 
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}