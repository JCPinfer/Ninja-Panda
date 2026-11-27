using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    [SerializeField] GameObject uiComoJugar;
    [SerializeField] GameObject uiInicio;

    void Start()
    {
        uiInicio.SetActive(true);
        uiComoJugar.SetActive(false);
    }
    public void Jugar()
    {

        // Cargar escena con el juego
        SceneManager.LoadScene("PokemonJuego"); 
    }

    public void Salir()
    {
        Application.Quit();    

    }

    public void ComoJugar()
    {
        uiComoJugar.SetActive(true);
        uiInicio.SetActive(false); 
    }

    public void VolverMenuPrincipal()
    {
        uiComoJugar.SetActive(false);
        uiInicio.SetActive(true);
    }
}
