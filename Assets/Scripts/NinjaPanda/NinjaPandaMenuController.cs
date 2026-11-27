using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NinjaPandaMenuController : MonoBehaviour
{
    [SerializeField] GameObject menuPrincipal;
    [SerializeField] GameObject menuTutorial;

    [SerializeField] AudioClip sonidoInicio;
    [SerializeField] AudioSource jugarAudioSource;

    [SerializeField] AudioClip musicaFondo;
    [SerializeField] AudioSource musicaFondoSource;


    void Start()
    {
        musicaFondoSource.PlayOneShot(musicaFondo);
        menuPrincipal.SetActive(true);
        menuTutorial.SetActive(false);  
    }

    public void Jugar()
    {
        // Hago esto para que el sonido de inicio se reproduzca durante el cambio de escena
        var go = new GameObject("SonidoInicio");
        DontDestroyOnLoad(go);
        var src = go.AddComponent<AudioSource>();
        src.PlayOneShot(sonidoInicio);
        Destroy(go, sonidoInicio.length);

        SceneManager.LoadScene("Colisiones Panda Juego");

    }

    public void Tutorial()
    {
        menuPrincipal.SetActive(false);
        menuTutorial.SetActive(true);  
    }

    public void Volver()
    {
        menuPrincipal.SetActive(true);
        menuTutorial.SetActive(false);  
    }

}
