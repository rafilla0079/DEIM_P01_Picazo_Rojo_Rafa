using UnityEngine;
using DG.Tweening; 

public class EfectoSalto : MonoBehaviour
{
    
    public string TagDelTrigger = "Player";

    
    public float MultiplicadorEscala = 1.5f;


    public float DuracionEfecto = 0.2f;

    private void OnTriggerEnter2D(Collider2D otroObjeto)
    {
        if (otroObjeto.CompareTag(TagDelTrigger))
        {
            GameObject jugador = otroObjeto.gameObject;

           
            Vector3 escalaOriginal = jugador.transform.localScale;

            
            Vector3 escalaMaxima = escalaOriginal * MultiplicadorEscala;

            
            Sequence secuencia = DOTween.Sequence();

            
            secuencia.Append(
                jugador.transform.DOScale(escalaMaxima, DuracionEfecto)
            );

            
            secuencia.Append(
                jugador.transform.DOScale(escalaOriginal, DuracionEfecto)
            );

            
            secuencia.Play();

            
        }
    }
}