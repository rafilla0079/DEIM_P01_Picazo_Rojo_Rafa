using UnityEngine;

public class AgrandarYSaltar : MonoBehaviour
{
    
    [SerializeField] private Vector3 aumentoDeEscala = new Vector3(2f, 2f, 2f);

    
    [SerializeField] private float alturaDeSalto = 5f;

    
    private Vector3 escalaOriginal;

    
    private Vector3 posicionOriginal;

    void Start()
    {
        
        escalaOriginal = transform.localScale;
        posicionOriginal = transform.position;
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        
        if (other.CompareTag("Player"))
        {
            
            other.transform.localScale = escalaOriginal + aumentoDeEscala;

           
            other.transform.position = new Vector3(
                other.transform.position.x,
                other.transform.position.y + alturaDeSalto, // Sumamos  a la 'Y'
                other.transform.position.z
            );

            
            
             GetComponent<Collider>().enabled = false; 
        }
    }
}

