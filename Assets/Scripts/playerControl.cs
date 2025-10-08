using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class playerControl : MonoBehaviour
{
    public float velocidadMovimiento = 5f;
    public float fuerzaSalto = 5f;
    public float sensibilidadGiro = 10f;
    public Transform camaraPrincipal; // Asigna la cámara principal o un objeto "objetivo" de la cámara
    public LayerMask capaDeSuelo;

    private Rigidbody rb;
    private bool estaEnElSuelo;

    [SerializeField] Animator anim;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        anim = GetComponentInChildren<Animator>(); // o GetComponent<Animator>() si el Animator está en el mismo objeto
    }

    void FixedUpdate()
    {
        // Obtener la entrada del teclado para el movimiento
        float entradaHorizontal = Input.GetAxis("Horizontal");
        float entradaVertical = Input.GetAxis("Vertical");

        Vector3 direccionMovimiento = new Vector3(entradaHorizontal, 0f, entradaVertical).normalized;

        if (direccionMovimiento.magnitude >= 0.1f)
        {
            // Calcula la rotación del jugador en base a la cámara
            float anguloObjetivo = Mathf.Atan2(direccionMovimiento.x, direccionMovimiento.z) * Mathf.Rad2Deg + camaraPrincipal.eulerAngles.y;
            Quaternion rotacionObjetivo = Quaternion.Euler(0f, anguloObjetivo, 0f);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotacionObjetivo, sensibilidadGiro * Time.fixedDeltaTime);

            // Mueve el personaje en la dirección en la que está mirando
            Vector3 moverEnDireccion = Quaternion.Euler(0f, anguloObjetivo, 0f) * Vector3.forward;
            rb.linearVelocity = new Vector3(moverEnDireccion.x * velocidadMovimiento, rb.linearVelocity.y, moverEnDireccion.z * velocidadMovimiento);

            // Establece la velocidad de la animación
            anim.SetFloat("Speed", direccionMovimiento.magnitude);
        }
        else
        {
            // Si no hay input, el personaje se detiene en el plano horizontal
            rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);

            // Si no hay input, el personaje se detiene
            rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
            anim.SetFloat("Speed", 0f); // Establece la velocidad a 0 para volver a Idle
        }
    }

    void Update()
    {
        // Salto si está en el suelo y se presiona espacio
        if (Input.GetKeyDown(KeyCode.Space) && estaEnElSuelo)
        {
            rb.AddForce(Vector3.up * fuerzaSalto, ForceMode.Impulse);
            estaEnElSuelo = false;
        }
    }

    // Comprobar si está en el suelo
    void OnCollisionEnter(Collision collision)
    {
        if (((1 << collision.gameObject.layer) & capaDeSuelo) != 0)
        {
            estaEnElSuelo = true;

             // Activa el Trigger de salto
            if (anim != null)
            {
                anim.SetTrigger("Jump");
            }
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (((1 << collision.gameObject.layer) & capaDeSuelo) != 0)
        {
            estaEnElSuelo = false;
        }
    }
}

