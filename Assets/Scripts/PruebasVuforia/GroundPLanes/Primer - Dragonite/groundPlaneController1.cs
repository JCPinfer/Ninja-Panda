using TMPro;
using UnityEngine;

public class groundPlaneController : MonoBehaviour
{
    private Rigidbody rb;
    private float velocidad = 0f;
    private float giroDragonite = 0f;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        // Al estar en 3D, usamos vector3
        Vector3 movimiento = transform.forward * velocidad * Time.deltaTime;
        rb.MovePosition(rb.position + movimiento);
        
        // Lógica de giro

        //if(velocidad != 0f) en caso que quisiera simular un coche
        float cantidadGiro = giroDragonite * Time.deltaTime;
        Quaternion giroTotal = Quaternion.Euler(0f, cantidadGiro, 0f); // Angulo de giro
        rb.MoveRotation(rb.rotation * giroTotal);

        // TODO: ARREGLAR PARA QUE UNA VEZ PULSAS, NO SIGA TIRANDO PARA SIEMPRE O SEA. 
        // QUE AL SOLTAR EL BOTON, VELOCIDAD Y GIRO DEVEN VOLVER A SER 0
    }

    public void Acelerar()
    {
        velocidad = 5f;
    }

    public void GirarDerecha()
    {
        giroDragonite = 40f;
    }

    public void GirarIzquierda()
    {
        giroDragonite = -40f;
    }

    public void Volver()
    {
        velocidad = -5f;
    }

    public void Agrandar()
    {
        Vector3 nuevaEscala = transform.localScale + Vector3.one * 1;
        transform.localScale = nuevaEscala;
   }

}