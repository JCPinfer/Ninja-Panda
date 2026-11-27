using UnityEngine;
using TMPro;
using Vuforia;
using Unity.VectorGraphics;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class PokemonGameController : MonoBehaviour
{
    #region VARIABLES
    [SerializeField] float tiempoTotal; // Posiblemente ir reduciendo el tiempo a cada 1 o 2 aciertos
    [Header("Texto pantalla")]
    [SerializeField] TextMeshProUGUI tiempoTxt;
    [SerializeField] TextMeshProUGUI puntosTxt;
    [SerializeField] TextMeshProUGUI objetivoEscaneado;
    
    [Header("Opciones")]
    [SerializeField] string[] opcionesPokemonMostrar = {"Dragonite","Hawlucha","Umbreon","Darkrai","Ampharos","Infernape","Rowlet","Pikachu","Mimikyu","Scrafty"};
    // Para imagenes, en vez de sombra, poner Image.color = black y despues pasarlo a white.
    [SerializeField] Sprite[] pokemonSprites; // Array Sprites
    
    //IMAGENES
    [Header("Imagenes Interfaz")]
    [SerializeField]private UnityEngine.UI.Image imagenJuego;
    [SerializeField]private UnityEngine.UI.Image imagenGameOver;
    
    [Header("GameOver y extras")]
    [SerializeField] TextMeshProUGUI nombreGameOver;
    [SerializeField] TextMeshProUGUI puntosGameover;
    [SerializeField] private float segundosRevelados;         

    [SerializeField] GameObject gameOver;
    [SerializeField] GameObject uiJuego;

    [Header("SFX")]
    [SerializeField] AudioClip sonidoAcierto;
    [SerializeField] AudioClip sonidoFallo;
    [SerializeField] AudioSource audioSource;

    // Lógica no Serializable
    private int puntos;
    private float tiempoAuxiliar; 
    private string pokemonActual;
    private Sprite pokemonBuscar;

    //Bools control de tiempo revelado
    private bool revelando;
    private bool juegoTerminado;

    #endregion

    void Start()
    {
        //Elijo un pokemon al azar e inicializo siempre los puntos a 0
        ElegirNuevoPokemon();
        puntos = 0;
        
        //Inicio los respectivas paneles para evitar fallos
        gameOver.SetActive(false);
        uiJuego.SetActive(true);

        tiempoAuxiliar = tiempoTotal;
        revelando = false;
        juegoTerminado = false;

        objetivoEscaneado.text = "";

    }
    void Update()
    {
        if (revelando || juegoTerminado) 
            return;

        puntosTxt.text = $"Puntos : {puntos}";

        //Controlo que no se acaba el tiempo
        tiempoTotal -= Time.deltaTime;
        if (tiempoTotal <= 0)
        {
            MostrarGameOver();
        }
        else
            tiempoTxt.text = tiempoTotal.ToString("F1"); 
    }

    private void ElegirNuevoPokemon()
    {
        
        int posicionAleatoria = Random.Range(0, opcionesPokemonMostrar.Length);
        
        pokemonActual = opcionesPokemonMostrar[posicionAleatoria];

        pokemonBuscar = pokemonSprites[posicionAleatoria];

        imagenJuego.sprite = pokemonBuscar;

        imagenJuego.color = Color.black;
    }

    /*
    Chequea que el imageTarget coincide, comparando string del pokemon escaneado.
    Caso coincida:
    - Adiciona punto
    - Elige otro pokemon
    - Diminuye el tiempo total en 1 segundo
    - Pausar por algunos segundos y tocar sonido de victoria

    Caso NO coincida:
    - Invoca función de game over
    */
    public void chequear(string pokemonEscaneado)
    {
        if (revelando || juegoTerminado) 
            return;

        if ( pokemonEscaneado == pokemonActual)
        {
            audioSource.PlayOneShot(sonidoAcierto);

            puntos++;
            tiempoAuxiliar -= 0.5f;

            StartCoroutine(RevelarYContinuar());
        }

        else
        {
            MostrarGameOver();
        }
    }

    /*
    Método que muestra el pokemon correcto, espera un tiempo y llama  ElegirNuevoPokemon para seguir el bucle de juego
    */
    private IEnumerator RevelarYContinuar()
    {
        revelando = true;                      
        imagenJuego.color = Color.clear;       

        yield return new WaitForSeconds(segundosRevelados); 

        ElegirNuevoPokemon();                  
        tiempoTotal = tiempoAuxiliar;          
        revelando = false;                    
    }

    public void Reiniciar()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); //Le indico que cargue la escena activa, de index actual
    }

    /*
    - Muestra pantalla de Game Over
    - Toca sonido de Game Over
    - Muestra el pokemon que era en la pantalla, incluyendo el nombre debajo del bicho e imagen
    */
    private void MostrarGameOver()
    {
        juegoTerminado = true;

        audioSource.PlayOneShot(sonidoFallo);

        nombreGameOver.text = pokemonActual;
        puntosGameover.text = $"Puntos : {puntos}";

        imagenGameOver.sprite = pokemonBuscar;
        gameOver.SetActive(true);
        uiJuego.SetActive(false);
    }
}
