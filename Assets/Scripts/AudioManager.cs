
using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Musica")]
    [SerializeField] private AudioClip musicaMenu;
    [SerializeField] private AudioClip musicaVictoria;
    [SerializeField] private float volumenMusica = 0.5f;

    [Header("Sonido ambiente")]
    [SerializeField] private AudioClip sonidoAmbiente;
    [SerializeField] private float volumenAmbiente = 0.5f;

    [Header("Efectos de sonido")]
    [SerializeField] private AudioClip sonidoMuerte;
    [SerializeField] private AudioClip sonidoVictoria;
    [SerializeField] private AudioClip sonidoMoneda;
    [SerializeField] private AudioClip sonidoDobleSalto;
    [SerializeField] private AudioClip sonidoPuerta;
    [SerializeField] private AudioClip sonidoDano;
    [SerializeField] private AudioClip sonidoLlave;
    [SerializeField] private AudioClip sonidoRebote;

    [SerializeField] private float volumenEfectos = 1f;

    [Header("Nombres de escenas")]
    [SerializeField] private string escenaMenu = "MenuPrincipal";
    [SerializeField] private string escenaVictoria = "FinNivel";
    [SerializeField] private string escenaNivel1 = "NivelPlataformas";
    [SerializeField] private string escenaNivel2 = "Nivel2";

    private AudioSource fuenteMusica;
    private AudioSource fuenteAmbiente;
    private AudioSource fuenteEfectos;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        AudioSource[] fuentes = GetComponents<AudioSource>();

        if (fuentes.Length < 3)
        {
            while (fuentes.Length < 3)
            {
                gameObject.AddComponent<AudioSource>();
                fuentes = GetComponents<AudioSource>();
            }
        }

        fuenteMusica = fuentes[0];
        fuenteAmbiente = fuentes[1];
        fuenteEfectos = fuentes[2];

        fuenteMusica.loop = true;
        fuenteMusica.playOnAwake = false;
        fuenteMusica.volume = volumenMusica;

        fuenteAmbiente.loop = true;
        fuenteAmbiente.playOnAwake = false;
        fuenteAmbiente.volume = volumenAmbiente;

        fuenteEfectos.playOnAwake = false;
        fuenteEfectos.volume = volumenEfectos;
    }

    private void Start()
    {
        SceneManager.sceneLoaded += AlCargarEscena;

        ConfigurarAudio(SceneManager.GetActiveScene().name);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= AlCargarEscena;
            Instance = null;
        }
    }

    private void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        ConfigurarAudio(escena.name);
    }

    private void ConfigurarAudio(string nombreEscena)
    {
        if (nombreEscena == escenaMenu)
        {
            ReproducirMusica(musicaMenu);
            DetenerAmbiente();
        }
        else if (nombreEscena == escenaVictoria)
        {
            ReproducirMusica(musicaVictoria);
            DetenerAmbiente();
        }
        else if (nombreEscena == escenaNivel1 ||
                 nombreEscena == escenaNivel2)
        {
            DetenerMusica();
            ReproducirAmbiente();
        }
        else
        {
            DetenerMusica();
            DetenerAmbiente();
        }
    }

    private void ReproducirMusica(AudioClip clip)
    {
        if (clip == null)
            return;

        if (fuenteMusica.clip == clip && fuenteMusica.isPlaying)
            return;

        fuenteMusica.Stop();
        fuenteMusica.clip = clip;
        fuenteMusica.Play();
    }

    private void ReproducirAmbiente()
    {
        if (sonidoAmbiente == null)
            return;

        if (fuenteAmbiente.clip == sonidoAmbiente &&
            fuenteAmbiente.isPlaying)
            return;

        fuenteAmbiente.Stop();
        fuenteAmbiente.clip = sonidoAmbiente;
        fuenteAmbiente.Play();
    }

    private void DetenerMusica()
    {
        fuenteMusica.Stop();
        fuenteMusica.clip = null;
    }

    private void DetenerAmbiente()
    {
        fuenteAmbiente.Stop();
        fuenteAmbiente.clip = null;
    }

    public void ReproducirMuerte()
    {
        ReproducirEfecto(sonidoMuerte);
    }

    public void ReproducirVictoria()
    {
        ReproducirEfecto(sonidoVictoria);
    }

    public void ReproducirMoneda()
    {
        ReproducirEfecto(sonidoMoneda);
    }

    public void ReproducirDobleSalto()
    {
        ReproducirEfecto(sonidoDobleSalto);
    }

    public void ReproducirPuerta()
    {
        ReproducirEfecto(sonidoPuerta);
    }

    public void ReproducirDano()
    {
        ReproducirEfecto(sonidoDano);
    }

    public void ReproducirLlave()
    {
        ReproducirEfecto(sonidoLlave);
    }

    public void ReproducirRebote()
    {
        ReproducirEfecto(sonidoRebote);
    }

    private void ReproducirEfecto(AudioClip clip)
    {
        if (clip != null)
            fuenteEfectos.PlayOneShot(clip, volumenEfectos);
    }
}
