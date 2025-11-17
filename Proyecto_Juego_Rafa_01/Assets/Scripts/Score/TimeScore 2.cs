using UnityEngine;
using UnityEngine.UI; // Solo si quiero mostrar los puntos en pantalla
using TMPro;
using Unity.VisualScripting;

public class TimeScore2 : MonoBehaviour
{
    public TextMeshProUGUI scoreText; // Arrastra aquí un objeto de texto de UI
    public float pointsPerSecond = 1f; // Puntos que ganas por segundo
    public int losePoints = 10; //Puntos que pierdes al chocar

    private float score = 0f;
    private float bestScore;

    


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //suma puntos con el tiempo
        score += pointsPerSecond * Time.deltaTime;

        //Actualiza el texto (redondeando)
        if (scoreText != null )
            scoreText.text = "Puntos:" + Mathf.FloorToInt( score );


        if (Input.GetKeyUp( KeyCode.Tab ))
        {
            CheckBestScore();
        }

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        //Si el jugador choca con un objeto con la etiqueta "Peligro", pierde puntos
        if (collision.gameObject.CompareTag("Peligro"))
        {
            score -= losePoints;

            //Evita que el puntaje sea negativo

            if (score < 0) score = 0;

        }
    }


    private void CheckBestScore() //Función Privada
    {


        
       
        if (score >= PlayerPrefs.GetFloat("MaxScore"))
        {
            PlayerPrefs.SetFloat("MaxScore", score);
            bestScore = score;
        }
    }







}
