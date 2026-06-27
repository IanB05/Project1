using UnityEngine;

// Asegura que el objeto tenga un Rigidbody asignado automáticamente
[RequireComponent(typeof(Rigidbody))]
public class ControlMovimiento : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    public float velocidad = 8.0f;

    private Rigidbody rb;
    private float entradaX;
    private float entradaZ;

    void Start()
    {
        // Captura el componente Rigidbody al iniciar el juego
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Registra las entradas del jugador en cada fotograma
        entradaX = Input.GetAxis("Horizontal");
        entradaZ = Input.GetAxis("Vertical");
    }

    void FixedUpdate()
    {
        // Aplica el movimiento físico en un intervalo de tiempo constante
        Vector3 velocidadMovimiento = new Vector3(entradaX, 0.0f, entradaZ) * velocidad;
        
        // Mantiene la velocidad actual en el eje Y (gravedad) para evitar caídas lentas
        velocidadMovimiento.y = rb.linearVelocity.y; 

        // Aplica la velocidad final al Rigidbody
        rb.linearVelocity = velocidadMovimiento;
    }
}
