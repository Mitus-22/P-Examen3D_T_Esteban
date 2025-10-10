using UnityEngine;
using UnityEngine.SceneManagement;

public class playerControl : MonoBehaviour
{
    CharacterController controller;
    public int enemykilled = 0;
    float speed = 10f,
                           jump = 10f,
                           gravity = -9.81f;

    Vector3 Movimiento;
    [SerializeField] GameObject disparo;
    [SerializeField] GameObject jetpack;
    Animator anim;

    public static bool F = false;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        anim = GetComponent<Animator>();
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

        if (Input.GetKeyDown(KeyCode.F))
        {
            F = true;
        }
        if (Input.GetKeyUp(KeyCode.F))
        {
            F = false;
        }


        Movimiento.y += gravity * Time.deltaTime;
        controller.Move(Movimiento * Time.deltaTime);

        //Si le das al boton izquierdo del raton (0) crea un Poryectil en la misma posicion y rotacion que el personaje
        if (Input.GetMouseButtonDown(1))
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
        else if (other.gameObject.CompareTag("Item"))
        {
            Destroy(other.gameObject);
            Debug.Log("Collision with item");
        }
    }

    bool tocandoSuelo()
    {
        return Physics.Raycast(transform.position,
                               Vector3.down,
                               0.2f);
    }
    

}