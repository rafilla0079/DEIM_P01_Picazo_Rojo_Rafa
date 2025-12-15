using UnityEngine;
using DG.Tweening; // Necesario para usar DOTween

public class EfectoEscalaConBloqueo : MonoBehaviour
{
   
    public string tagDeActivacion = "Salta";
    public float escalaCrecimiento = 1.5f;
    public float duracionCrecimiento = 0.20f;
    public float duracionRetorno = 0.30f;

 
    public static bool jugadorEstaBloqueado = false;

    private Vector3 escalaOriginal;

    void Start()
    {
        // Guardamos la escala actual al empezar
        escalaOriginal = transform.localScale;
        // Aseguramos que el jugador no esté bloqueado al inicio del juego
        jugadorEstaBloqueado = false;
    }

  
    private void OnTriggerEnter2D(Collider2D other)
    {
        
        if (other.CompareTag(tagDeActivacion) && !jugadorEstaBloqueado)
        {
            
            jugadorEstaBloqueado = true;

            
            transform.DOKill();

           
            transform.DOScale(escalaCrecimiento, duracionCrecimiento)
                .SetEase(Ease.OutQuad)
                .OnComplete(() =>
                {
                    
                    transform.DOScale(escalaOriginal, duracionRetorno)
                        .SetEase(Ease.InQuad)
                        .OnComplete(() =>
                        {
                            
                            jugadorEstaBloqueado = false;
                        });
                });
        }
    }
}