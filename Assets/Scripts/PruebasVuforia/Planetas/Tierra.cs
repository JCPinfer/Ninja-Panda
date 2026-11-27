using UnityEngine;
using Vuforia;
using TMPro;

public class Tierra : MonoBehaviour
{
    private ObserverBehaviour observer;
    [SerializeField] TextMeshProUGUI textoTierra;
    [SerializeField] string planetaImageTarget;
    public GameController controladorJuego;

    void Awake()
    {
        observer = GetComponent<ObserverBehaviour>();
    }

    private void OnEnable()
    {
        if (observer != null)
            observer.OnTargetStatusChanged += OnTargetStatusChanges;
    }
    
    private void OnDisable()
    {
        if (observer != null)
            observer.OnTargetStatusChanged -= OnTargetStatusChanges;
    }

    private void OnTargetStatusChanges(ObserverBehaviour behaviour, TargetStatus status)
    {
        //Logica de juego

        textoTierra.text = "Reconoce la tierra";
        controladorJuego.chequear("Tierra");
    }

}
