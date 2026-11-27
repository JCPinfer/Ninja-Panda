using UnityEngine;

public class EnemigoController : MonoBehaviour
{
    [SerializeField] SueloController juegoSueloController;

    [SerializeField] float escalaGravedad = 0.3f;

    [Header("Audio")]
    
    private Rigidbody rb;    

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
    }

    void FixedUpdate()
    {
        rb.AddForce(Physics.gravity * escalaGravedad, ForceMode.Acceleration);
    }

    private void OnCollisionEnter(Collision collision)
    {
        
        if (collision.gameObject.CompareTag("Suelo")) 
        {
            if ( gameObject.CompareTag("Enemigo") )
            {
                SueloController.instanciaJuego.ChoqueSueloEnemigo(transform.position);
            }

            if (gameObject.CompareTag("Amigo"))
            {   
                SueloController.instanciaJuego.ChoqueSueloAmigo();
            }

            Destroy(gameObject);
        }

        if (collision.gameObject.CompareTag("Proyectil"))
        {

            if ( gameObject.CompareTag("Enemigo") )
            {
                SueloController.instanciaJuego.ColisionProyectilEnemigo(transform.position);
            }

            if (gameObject.CompareTag("Amigo"))
            {   
                SueloController.instanciaJuego.ColisionProyectilAmigo(transform.position);
            }

            Destroy(gameObject);
        }
    
    }
}
