using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneTransition : MonoBehaviour
{
    [Header("References")]
    public CanvasGroup fadeCanvas;
    public CanvasGroup menuCanvas;
    public AudioSource menuMusic;
    public AudioSource sfxSource;
    public AudioClip startSound;

    [Header("Settings")]
    public float fadeDuration = 4f;
    public float blackScreenDelay = 1.5f;
    public string nextScene = "Prologue";

    private bool isTransitioning = false;

    private void Awake()
    {
        fadeCanvas.alpha = 0f;
        fadeCanvas.blocksRaycasts = false;
    }

    public void StartGame()
    {
        if (isTransitioning)
            return;

        isTransitioning = true;

        if (sfxSource != null && startSound != null)
            sfxSource.PlayOneShot(startSound);

        StartCoroutine(Transition());
    }

    private IEnumerator Transition()
    {
        menuCanvas.interactable = false;
        menuCanvas.blocksRaycasts = false;

        float startVolume = menuMusic.volume;

        yield return new WaitForSecondsRealtime(0.3f);

        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / fadeDuration);
            float smooth = Mathf.SmoothStep(0f, 1f, t);

            fadeCanvas.alpha = smooth;
            menuMusic.volume = Mathf.Lerp(startVolume, 0f, smooth);

            yield return null;
        }

        fadeCanvas.alpha = 1f;
        menuMusic.volume = 0f;

        yield return new WaitForSecondsRealtime(blackScreenDelay);

        SceneManager.LoadScene(nextScene);
    }
}
