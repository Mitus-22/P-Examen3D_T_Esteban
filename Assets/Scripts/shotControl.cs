using UnityEngine;

public class shotControl : MonoBehaviour
{
    Rigidbody rb;
    [SerializeField] float power = 50f;
    public playerControl owner;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = false;
        rb.useGravity = false;

        // Disparo hacia adelante
        rb.AddForce(transform.forward * power, ForceMode.Impulse);

        // Destruir automáticamente después de 1.5 segundos
        Invoke(nameof(clean), 1.5f);
    }

    void OnCollisionEnter(Collision other)
    {
        // Solo actúa si golpea a un enemigo
        if (other.gameObject.CompareTag("Enemy"))
        {
            enemyControl enemigo = other.gameObject.GetComponent<enemyControl>();
            if (enemigo != null)
            {
                enemigo.Detener();
            }
            
            other.gameObject.GetComponent<enemyControl>()?.Detener();
            if (owner != null)
            {
                owner.enemykilled++;
            }
            
            clean();

        }

    }

    void clean()
    {
        Destroy(gameObject);
    }
}
