using UnityEngine;

public class cameraControl : MonoBehaviour
{
    float velocidadRotacion;
    public Transform player;
    public Transform target;
    float mouseX;
    float mouseY;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        velocidadRotacion = 1f;
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {
        mouseX += Input.GetAxis("Mouse X") * velocidadRotacion;
        mouseY -= Input.GetAxis("Mouse Y") * velocidadRotacion;
        mouseY = Mathf.Clamp(mouseY, -45, 60);

        transform.LookAt(target);
        target.rotation = Quaternion.Euler(mouseY, mouseX, 0);
        player.rotation = Quaternion.Euler(0,mouseX,0); 

    }

}