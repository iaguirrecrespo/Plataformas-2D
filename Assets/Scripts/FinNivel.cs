
using UnityEngine;
using UnityEngine.SceneManagement;

public class FinNivel : MonoBehaviour
{
    [SerializeField] private string escenaNivel = "NivelPlataformas";
    [SerializeField] private string escenaMenu = "MenuPrincipal";

    private void Start()
    {
        Time.timeScale = 1f;

        // Sonido al completar el juego.
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.ReproducirVictoria();
        }
    }

    public void Reintentar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(escenaNivel);
    }

    public void VolverAlMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(escenaMenu);
    }
}
