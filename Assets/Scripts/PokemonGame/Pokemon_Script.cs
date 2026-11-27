using TMPro;
using UnityEngine;
using Vuforia;

public class Pokemon_Script : MonoBehaviour
{
    private ObserverBehaviour observer;
    //[SerializeField] string pokemonImageTarget;
    [SerializeField] string pokemonName;
    public PokemonGameController controladorJuego;
    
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
        if(status.Status == Status.TRACKED) 
        {
            controladorJuego.chequear(pokemonName);
        }
    }

}