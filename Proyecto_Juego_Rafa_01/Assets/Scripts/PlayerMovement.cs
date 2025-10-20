using UnityEngine;
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    public float speed = 3f;   // Velocidad de movimiento
    private Rigidbody2D rb;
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




    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Arbol")
        {
            Destroy(gameObject);
        }
    }






}