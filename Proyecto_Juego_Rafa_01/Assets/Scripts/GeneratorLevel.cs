using UnityEngine;
using System.Collections.Generic;
public class GeneratorLevel : MonoBehaviour
{
       
    private static GeneratorLevel instance;

    public List<GameObject> piece;

    private void Awake()
    {   //Inicializacion del singleton
        instance = this;
    }
    void Start()
    {
        
    }

    
    void Update()
    {
        
    }



    public static void AddNewPiece()
    {
        //Objeto aleatorio de la lista
        Instantiate(instance.piece[Random.Range(0, instance.piece.Count)], new Vector3(0, -20, 0), Quaternion.identity);
    }

    
}
