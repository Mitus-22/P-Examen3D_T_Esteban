using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class enemyControl : MonoBehaviour
{
    public Transform[] patrolPoints;
    int currentPoint = 0;

    public float detectionRange = 10f;
    public float attackRange = 1.5f;

    NavMeshAgent agent;
    Animator anim;
    Transform player;

    Rigidbody rb;

    bool isDead = false;

    void Start()
    {
        agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        anim = GetComponent<Animator>();
        player = GameObject.FindGameObjectWithTag("Player").transform;

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = true; // ✅ el enemigo no usa físicas

        GoToNextPoint();
    }


    void Update()
    {
        if (isDead) return;

        float distance = Vector3.Distance(transform.position, player.position);

        // Si el jugador está cerca, perseguir
        if (distance < detectionRange)
        {
            agent.SetDestination(player.position);
            anim.SetBool("Walking", true);

            // Si está muy cerca, reiniciar la escena
            if (distance < attackRange)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }
        else
        {
            // Si llega al punto, pasar al siguiente
            if (!agent.pathPending && agent.remainingDistance < 0.5f)
                GoToNextPoint();

            anim.SetBool("Walking", true);
        }
    }

    void GoToNextPoint()
    {
        if (patrolPoints.Length == 0) return;
        agent.destination = patrolPoints[currentPoint].position;
        currentPoint = (currentPoint + 1) % patrolPoints.Length;
    }

    public void Detener()
    {
        isDead = true;
        agent.isStopped = true;
        agent.updateRotation = false;
        agent.updatePosition = false;
        anim.SetTrigger("Crouch");

        if (rb != null)
        {
            rb.constraints = RigidbodyConstraints.FreezeAll;
        }
    }

    void OnCollisionEnter(Collision other)
    {
        if (isDead) return;

        // Seguridad adicional si el jugador toca al enemigo
        if (other.gameObject.CompareTag("Player"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}

