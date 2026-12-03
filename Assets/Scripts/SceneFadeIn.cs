using UnityEngine;
using System.Collections;

public class SceneFadeIn : MonoBehaviour
{
    public CanvasGroup fadeCanvas;
    public float delay = 0.5f;
    public float duration = 2f;

    private void Awake()
    {
        fadeCanvas.alpha = 1f;
    }

    private IEnumerator Start()
    {
        yield return new WaitForSecondsRealtime(delay);

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(
                elapsed / duration
            );

            fadeCanvas.alpha = 1f -
                Mathf.SmoothStep(0f, 1f, t);

            yield return null;
        }

        fadeCanvas.alpha = 0f;
        fadeCanvas.blocksRaycasts = false;
    }
}
