using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SueloController : MonoBehaviour
{
    [Header("Entidades")]
    [SerializeField] GameObject prefabEnemigo;
    [SerializeField] GameObject prefabAmigo;

    [Header("Particulas")]
    [SerializeField] GameObject particulaDanioAmigo;
    [SerializeField] GameObject particulaDanioEnemigo;

    [Header("UI")]
    [SerializeField] TextMeshProUGUI textoPuntuacion;
    [SerializeField] TextMeshProUGUI tiempoTxt;
    [SerializeField] TextMeshProUGUI textoGameOverPuntuacionFinal;
    [SerializeField] GameObject juegoUI;
    [SerializeField] GameObject gameOverUI;

    [Header("Audio")]
    [SerializeField] AudioClip findDeJuegoAudio;
    [SerializeField] AudioSource audioSourceFinDeJuego;
    [SerializeField] AudioClip danioAmigo;
    [SerializeField] AudioSource danioAmigoSource;

    [SerializeField] AudioClip danioEnemigo;
    [SerializeField] AudioSource danioEnemigoSource;
    [SerializeField] AudioSource musicaJuegoSource;

    public bool juegoActivo = false;
    private float alturaEnemigos = 3.0f;
    private float distanciaenemigos = 3.5f;
    private float rangoSpawn = 1.0f;

    private int puntuacion;

    // Lógica de control de tiempo

    private float tiempo = 60f; 

    //Variables estaticas: Variable publica que esta siempre instanciada
    public static SueloController instanciaJuego;

    void Start()
    {
        puntuacion = 0;
        juegoUI.SetActive(true);
        gameOverUI.SetActive(false);
    }

    private void Awake()
    {
        if (instanciaJuego == null)
        {
            instanciaJuego = this;
        }
    }

    void Update()
    {
        // Gestión de tiempo
        if ( juegoActivo == true)
        {
            tiempo -= Time.deltaTime;
            if ( tiempo <= 0)
            {
                mostrarFinDePartida();
            }
            else
                tiempoTxt.text = tiempo.ToString("F1");
        }
    }

    private void mostrarFinDePartida()
    {
        juegoActivo = false;

        StopAllCoroutines();

        musicaJuegoSource.Stop();
        audioSourceFinDeJuego.PlayOneShot(findDeJuegoAudio);
        
        if(puntuacion < 0)
            textoGameOverPuntuacionFinal.text = $"{puntuacion} \n Tienes mucho que mejorar...";

        else
            textoGameOverPuntuacionFinal.text = $"{puntuacion}";

        gameOverUI.SetActive(true);
        juegoUI.SetActive(false);
    }

    public void IniciarJuego()
    {
        if (!juegoActivo)
        {
            juegoActivo = true;
            textoPuntuacion.text = $"{puntuacion}";
            StartCoroutine(GenerarObjetos());
        }
    }

    IEnumerator GenerarObjetos()
    {
        while (juegoActivo)
        {
            yield return new WaitForSeconds(0.9f);
            
            Vector3 posicionAleatoria = transform.position + new Vector3(
                Random.Range(-rangoSpawn, rangoSpawn),
                alturaEnemigos,
                distanciaenemigos
            );
            //Veo si generar enemigo o amigo
            //Operador ternario
            GameObject prefabAInstanciar = ( Random.value > 0.2f ) ? prefabEnemigo : prefabAmigo;

            // Quaternion en este caso == Rotacion
            Instantiate(prefabAInstanciar, posicionAleatoria, Quaternion.identity, transform);

        }
    }
    #region  Choque/Colisiones
    public void ChoqueSueloEnemigo(Vector3 posicion)
    {
        puntuacion--;
        textoPuntuacion.text = $"{puntuacion}";
        CrearParticulas(particulaDanioEnemigo, posicion);
    }

    public void ChoqueSueloAmigo()
    {
        puntuacion++;
        textoPuntuacion.text = $"{puntuacion}";
    }

    public void ColisionProyectilEnemigo(Vector3 posicion)
    {
        puntuacion++;
        textoPuntuacion.text = $"{puntuacion}";
        danioEnemigoSource.PlayOneShot(danioEnemigo);
        CrearParticulas(particulaDanioEnemigo, posicion);
    }

    public void ColisionProyectilAmigo(Vector3 posicion)
    {
        puntuacion--;
        textoPuntuacion.text = $"{puntuacion}";
        danioAmigoSource.PlayOneShot(danioAmigo, 1.5f );
        CrearParticulas(particulaDanioAmigo, posicion);
    }

    #endregion
 

    public void Reintentar()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void VolverAlMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    private void CrearParticulas(GameObject prefabParticulas, Vector3 posicion)
    {
        if (prefabParticulas == null) 
            return;

        GameObject particulas = Instantiate(prefabParticulas, posicion, Quaternion.identity);
        Destroy(particulas, 2f); // Se elimina solo para no acumular objetos
    }
}
