using UnityEngine;
using UnityEngine.Rendering.Universal; // Necesario para controlar Light2D

public class Antorcha : MonoBehaviour
{
    [SerializeField] private Light2D luzAntorcha; 
    [SerializeField] private float intensidadMinima = 0.8f;
    [SerializeField] private float intensidadMaxima = 1.4f;
    [SerializeField] private float velocidadParpadeo = 5f;

    private float semillaAleatoria;
    
    
    private void Start()
    {
        // Si no se asignó en el inspector, busca el componente en este mismo objeto
        if (luzAntorcha == null) 
            luzAntorcha = GetComponent<Light2D>();

        // Evita que todas las antorchas de la escena parpadeen exactamente igual
        semillaAleatoria = Random.Range(0f, 100f);
    }

    // Update is called once per frame
    private void Update()
    {
        // Genera un valor suave que oscila entre 0 y 1 con el tiempo
        float ruido = Mathf.PerlinNoise(semillaAleatoria, Time.time * velocidadParpadeo);


        // Interpola la intensidad entre el minimo y el maximo segun el ruido
        luzAntorcha.intensity = Mathf.Lerp(intensidadMinima, intensidadMaxima, ruido);
    }
}
