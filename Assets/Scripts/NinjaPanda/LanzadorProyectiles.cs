using UnityEngine;
using UnityEngine.InputSystem;

public class LanzadorProyectiles : MonoBehaviour
{
    [SerializeField] GameObject prefabProyectil;
    [SerializeField] int fuerzaProyectil = 40;

    void Start()
    {
        
    }

    void Update()
    {
        Vector2 posicionPantalla;

        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            posicionPantalla = Touchscreen.current.primaryTouch.position.ReadValue();

            Ray rayo = Camera.main.ScreenPointToRay(posicionPantalla);

            Vector3 posicionSalida = Camera.main.transform.position + (rayo.direction) ;
            GameObject bala = Instantiate( prefabProyectil, posicionSalida, Quaternion.LookRotation(rayo.direction) ); //En este caso, Quaternion esta dirigido a donde mira la camara

            Rigidbody rb = bala.GetComponent<Rigidbody>();

            rb.AddForce(rayo.direction * fuerzaProyectil , ForceMode.Impulse );

            //SueloController.instanciaJuego.Depurar("Toco pantalla en posicion: " + posicionPantalla.x );
        } 
    }
}
