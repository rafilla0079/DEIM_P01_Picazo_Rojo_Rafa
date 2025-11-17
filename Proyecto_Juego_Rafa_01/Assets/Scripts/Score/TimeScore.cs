using UnityEngine;
using UnityEngine.UI; // Solo si quiero mostrar los puntos en pantalla
using TMPro;

public class TimeScore : MonoBehaviour
{
    public TextMeshProUGUI scoreText; // Arrastra aquí un objeto de texto de UI
    public TextMeshProUGUI gameOverText;//Para Monstrar "Game Over"
    public float pointsPerSecond = 1f; // Puntos que ganas por segundo
    public float maxScore = 100;

    private float score = 0f;
    private bool gameOver = false;

    void Update()
    {

        if (gameOver) return; //Si ya termino, no seguir sumando

        //Aumenta puntos con el tiempo
        score += pointsPerSecond * Time.deltaTime;

        //Actualiza el texto
        if (scoreText != null)
            scoreText.text = "Puntos:" + Mathf.FloorToInt(score);

        //Comprueba si llego al puntaje maximo
        if (score >= maxScore)
        {
            GameOver();
        }

    }

     void Start()
    {
        if (gameOver != null)
            gameOverText.gameObject.SetActive(false); //Oculta el texto al inicio

    }



    void GameOver()
    {
        gameOver = true;
        Time.timeScale = 0f;       //Detiene el juego

        if(gameOverText != null)
        {
            gameOverText.text = "GAME OVER";
            gameOverText.gameObject.SetActive(true);
        }
    }






}