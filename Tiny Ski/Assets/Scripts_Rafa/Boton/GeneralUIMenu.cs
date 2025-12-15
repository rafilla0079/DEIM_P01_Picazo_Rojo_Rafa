using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;
using UnityEngine.UI;

public class GeneralUIMenu : MonoBehaviour
{
    public RectTransform titleRect; 
    public RectTransform startButton;
    public RectTransform creditsButton;
    public RectTransform salirButton;

    public Ease startButtonEase;

    
    public float initialAnimationDuration = 1.5f;

    public Image FadeScreen;

    private void Start()
    {
        // Ocultar todos los elementos al inicio para que la animación de aparición sea visible
        titleRect.localScale = Vector3.zero;
        startButton.localScale = Vector3.zero;
        creditsButton.localScale = Vector3.zero;
        salirButton.localScale = Vector3.zero;

        // Animación del Título (aparece primero)
        titleRect.DOScale(2, initialAnimationDuration / 2f).SetEase(startButtonEase).OnComplete(AnimateButtons);
    }

    private void AnimateButtons()
    {
        
        startButton.DOScale(2, initialAnimationDuration).SetEase(startButtonEase).OnComplete(() =>
        {
            
            startButton.DOShakePosition(1, strength: 5, vibrato: 100).SetLoops(-1);
        });

        
        creditsButton.DOScale(2, initialAnimationDuration)
            .SetEase(startButtonEase)
            .SetDelay(0.2f) 
            .OnComplete(() =>
            {
                creditsButton.DOShakePosition(1, strength: 5, vibrato: 100).SetLoops(-1);
            });

        salirButton.DOScale(2, initialAnimationDuration)
            .SetEase(startButtonEase)
            .SetDelay(0.4f) 
            .OnComplete(() =>
            {
                salirButton.DOShakePosition(1, strength: 5, vibrato: 100).SetLoops(-1);
            });
    }


    public void LoadGame()
    {
        FadeScreen.DOFade(1, 2).OnComplete(() =>
        {
            SceneManager.LoadScene("Game");
        });
    }


    public void LoadCredits()
    {
        FadeScreen.DOFade(1, 2).OnComplete(() =>
        {
            SceneManager.LoadScene("Credits");
        });
    }


    public void Salir()
    {
        Application.Quit();
    }
}