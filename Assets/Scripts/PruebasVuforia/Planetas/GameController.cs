using UnityEngine;
using TMPro;
using Vuforia;
using Unity.VectorGraphics;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    [SerializeField] float tiempoTotal = 10f;
    [SerializeField] TextMeshProUGUI tiempoTxt;
    [SerializeField] TextMeshProUGUI ObjetivoBuscarTxt;
    [SerializeField] string[] opcionesMostrar = { "Tierra", "Sol", "Mago" };
    [SerializeField] GameObject gameOver;

    [SerializeField] GameObject uiJuego;
    [SerializeField] AudioSource gameOverSound;


    //private int puntos = 0;

    void Start()
    {
        //Localizo a la primera opción. El resto tendremos que aplicar cierta logica 
        ElegirNuevoPlaneta();
        
        //Inicio los respectivas paneles para evitar fallos
        gameOver.SetActive(false);
        uiJuego.SetActive(true);
    }
    void Update()
    {
        //Controlo que no se acaba el tiempo
        tiempoTotal -= Time.deltaTime;
        if (tiempoTotal <= 0)
        {
            // Ha acabado la partida
            // tiempoTxt.text = "SE ACABA EL TIEMPO";

            //Desactivo el panel de UI juego y activo Game over
            gameOver.SetActive(true);
            uiJuego.SetActive(false);
            gameOverSound.Play();
            
        }
        else
            tiempoTxt.text = tiempoTotal.ToString("F1"); //Cuanto mayor el numero, mas decimales
    }

    private void ElegirNuevoPlaneta()
    {
        int posicionAleatoria = Random.Range(0, opcionesMostrar.Length);

        ObjetivoBuscarTxt.text = opcionesMostrar[posicionAleatoria];
    }

    public void chequear(string planetaEncontrado)
    {/*
        if ( planetaEncontrado == textoTierra.text)
        {
            //Acierto -> Contar puntos y generar nuevo elemento a buscar
        }
        else
        {
            //Error
        }*/
    }

    public void Reiniciar()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); //Le indico que cargue la escena activa, de index actual
    }
}
