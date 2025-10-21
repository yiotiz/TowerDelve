using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class SplashFade : MonoBehaviour
{
    [Header("UI References")]
    public Image GameOverImage;        // The fade image
    public GameObject gameOverPanel;   // The panel to show after fade

    [Header("Timing")]
    public float fadeInTime = 0.5f;
    public float stayTime = 1.5f;
    public float fadeOutTime = 0.5f;

    private void Start()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (GameOverImage != null)
        {
            GameOverImage.gameObject.SetActive(false);  
        }
    }

    public void OnPlayerDeath()
    {
        StartCoroutine(PlayGameOverSequence());
    }

    private IEnumerator PlayGameOverSequence()
    {
        // --- ENABLE Game Over image ---
        if (GameOverImage != null)
        {
            GameOverImage.gameObject.SetActive(true);
        }

        // Fade in
        FadeIn();
        yield return new WaitForSecondsRealtime(fadeInTime + stayTime);

        // Fade out
        FadeOut();
        yield return new WaitForSecondsRealtime(fadeOutTime);

        // --- CLEAN transition ---
        if (GameOverImage != null)
        {
            GameOverImage.canvasRenderer.SetAlpha(0f); 
            GameOverImage.gameObject.SetActive(false);
        }

        if (gameOverPanel != null)
        {
            yield return null;
            gameOverPanel.SetActive(true);
        }
    }

    private void FadeIn()
    {
        if (GameOverImage != null)
            GameOverImage.CrossFadeAlpha(1f, fadeInTime, false);
    }

    private void FadeOut()
    {
        if (GameOverImage != null)
            GameOverImage.CrossFadeAlpha(0f, fadeOutTime, false);
    }
}
