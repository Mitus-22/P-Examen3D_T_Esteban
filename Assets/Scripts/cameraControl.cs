using UnityEngine;

public class cameraControl : MonoBehaviour
{
    public Transform objetivo; // El GameObject que la cámara debe seguir (el jugador)
    public float distancia = 5.0f;
    public float altura = 2.0f;
    public float sensibilidadRaton = 2.0f;

    private float rotacionX = 0.0f;
    private float rotacionY = 0.0f;

    void LateUpdate()
    {
        if (objetivo == null) return;

        rotacionX += Input.GetAxis("Mouse X") * sensibilidadRaton;
        rotacionY -= Input.GetAxis("Mouse Y") * sensibilidadRaton;
        rotacionY = Mathf.Clamp(rotacionY, -30f, 60f); // Limita el ángulo vertical

        Quaternion rotacion = Quaternion.Euler(rotacionY, rotacionX, 0);
        Vector3 posicionObjetivo = objetivo.position - rotacion * Vector3.forward * distancia;
        posicionObjetivo.y += altura;

        transform.rotation = rotacion;
        transform.position = posicionObjetivo;
    }
}
