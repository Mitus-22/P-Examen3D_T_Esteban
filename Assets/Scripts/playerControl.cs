using UnityEditor.Callbacks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class playerControl : MonoBehaviour
{
    CharacterController controller;
    public int enemykilled = 0;
    float speed = 10f,
                           jump = 10f,
                           gravity = -9.81f;

    float jetForce = 20.0f;

    Vector3 Movimiento;
    [SerializeField] GameObject disparo;
    [SerializeField] GameObject jetpack;
    [SerializeField] ParticleSystem fire;
    [SerializeField] GameObject wintxt;
    Animator anim;

    Rigidbody rb;
    public Transform jetpackTransform;
    public Transform playerTransform;

    private bool isAttached;
    private bool isFlying;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        Movimiento.x = Input.GetAxis("Horizontal") * speed;
        Movimiento.z = Input.GetAxis("Vertical") * speed;
        //Transformo la dirección a ejes locales del personaje
        Movimiento = transform.TransformDirection(Movimiento);

        if (Input.GetKey(KeyCode.A) ||
            Input.GetKey(KeyCode.W) ||
            Input.GetKey(KeyCode.D) ||
            Input.GetKey(KeyCode.S))
        {
            anim.SetBool("Run", true);
        }
        else
        {
            anim.SetBool("Run", false);
        }

        if (Input.GetMouseButton(1) && isAttached)
        {
            if (!isFlying)
            {
                isFlying = true;
                fire.Play();
                anim.SetBool("Run", false);

                if (tocandoSuelo())
                Movimiento.y = 0f;
            }

            Movimiento.y += jetForce * Time.deltaTime;
            anim.SetBool("Jump", true);

            Debug.Log("Flying!");
        }
        else
        {
            if (isFlying)
            {
                isFlying = false;
                fire.Stop();
                anim.SetBool("Jump", false);
            }
        }

        if (!isFlying){

            if (tocandoSuelo())
            {
                if (Input.GetKeyDown(KeyCode.Space))
                {
                    Movimiento.y = jump;
                    anim.SetBool("Jump", true);
                }

                else
                {
                    anim.SetBool("Jump", false);
                }
            }

        }

        Movimiento.y += gravity * Time.deltaTime;
        controller.Move(Movimiento * Time.deltaTime);

        //Si le das al boton izquierdo del raton (0) crea un Poryectil en la misma posicion y rotacion que el personaje
        if (Input.GetMouseButtonDown(0))
        {
            Vector3 spawnPos = transform.position + transform.forward * 1f + Vector3.up * 1.2f;
            GameObject shot = Instantiate(disparo, spawnPos, transform.rotation);
            shot.GetComponent<shotControl>().owner = this;

        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            Debug.Log("Scene Reloaded");
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
            
        if (enemykilled >= 3)
        {
            jetpack.SetActive(true);
        }

    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            Debug.Log("Restart bc of collision with enemy");
        }

        if (other.CompareTag("Item"))
        {
            isAttached = true;
            jetpackTransform.parent = playerTransform;
            jetpackTransform.position = new Vector3(
                playerTransform.position.x,
                playerTransform.position.y + 0.5f,
                playerTransform.position.z
            );
            jetpackTransform.localRotation = Quaternion.Euler(0, 180, 0);
        }
        
        if (other.CompareTag("Finish"))
        {
            anim.SetTrigger("animWin");
            wintxt.SetActive(true);
            Debug.Log("You win!");
        }

    }

    bool tocandoSuelo()
    {
        return Physics.Raycast(transform.position,
                               Vector3.down,
                               0.2f);
    }
    

}