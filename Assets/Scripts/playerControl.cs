using UnityEngine;

public class playerControl : MonoBehaviour
{
    public float speed = 5f;           // Velocidad del movimiento
    public float mouseSensitivity = 2f; // Sensibilidad del ratón
    public Transform playerCamera;     // Cámara del jugador
    public float lookUpLimit = -60f;   // Limite hacia arriba
    public float lookDownLimit = 60f;  // Limite hacia abajo
    public float jumpForce = 5f;       // Fuerza de salto
    public LayerMask groundMask;       // Máscara de suelo (para verificar si el jugador está en el suelo)

    private float rotationX = 0f;      // Ángulo de rotación de la cámara
    private bool isGrounded;           // Verificación si el jugador está en el suelo
    private Rigidbody rb;              // Referencia al Rigidbody

    [SerializeField] Animator anim;

    void Start()
    {
        rb = GetComponent<Rigidbody>();  // Obtenemos el Rigidbody al iniciar
    }

    void Update()
    {
        // Comprobamos si estamos en el suelo
        isGrounded = Physics.Raycast(transform.position, Vector3.down, 1f, groundMask);

        // Movimiento del jugador con WASD
        float moveX = Input.GetAxis("Horizontal") * speed * Time.deltaTime;
        float moveZ = Input.GetAxis("Vertical") * speed * Time.deltaTime;
        transform.Translate(moveX, 0, moveZ);
        anim.SetBool("isRunning", true);

        // Movimiento de la cámara con el ratón
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = -Input.GetAxis("Mouse Y") * mouseSensitivity;

        // Rotar el jugador hacia la izquierda/derecha
        transform.Rotate(0, mouseX, 0);

        // Rotar la cámara hacia arriba/abajo (limitado)
        rotationX += mouseY;
        rotationX = Mathf.Clamp(rotationX, lookUpLimit, lookDownLimit);
        playerCamera.localRotation = Quaternion.Euler(rotationX, 0, 0);

        // Salto con la tecla Espacio (si está en el suelo)
        if (isGrounded && Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }

    }
}


