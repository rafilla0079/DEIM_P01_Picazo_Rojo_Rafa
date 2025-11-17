using UnityEngine;
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    public float speed = 3f;   // Velocidad de movimiento
    private Rigidbody2D rb;
    public float rayDistance = 0.3f; //Distancia del Raycast
    public LayerMask wallLayer; //capa donde estan las paredes / bordes

    private float moveInput;

    void Update()
    {
        float moveInput = 0f;

        // Movimiento con teclas A y D
        if (Input.GetKey(KeyCode.A))
            moveInput = -1f;
        else if (Input.GetKey(KeyCode.D))
            moveInput = 1f;

        // Mover al personaje
        transform.Translate(Vector2.right * moveInput * speed * Time.deltaTime);
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }





}