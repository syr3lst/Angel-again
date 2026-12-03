using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class PrologueController : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text prologueText;
    public CanvasGroup textGroup;
    public CanvasGroup continueGroup;

    [Header("Story")]
    [TextArea(2, 5)]
    public string[] lines;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip nextSound;

    [Header("Timing")]
    public float initialDelay = 1.5f;
    public float fadeInDuration = 1.2f;
    public float fadeOutDuration = 0.7f;
    public float finalDelay = 2f;

    [Header("Next Scene")]
    public string nextScene = "Act01";

    private int currentLine = 0;
    private bool canContinue = false;

    private void Start()
    {
        textGroup.alpha = 0f;
        continueGroup.alpha = 0f;

        StartCoroutine(BeginPrologue());
    }

    private void Update()
    {
        if (!canContinue)
            return;

        if (Input.GetMouseButtonDown(0) ||
            Input.GetKeyDown(KeyCode.Space) ||
            Input.GetKeyDown(KeyCode.Return))
        {
            canContinue = false;

            StartCoroutine(NextLine());
        }
    }

    private IEnumerator BeginPrologue()
    {
        yield return new WaitForSecondsRealtime(
            initialDelay
        );

        if (lines.Length == 0)
        {
            SceneManager.LoadScene(nextScene);
            yield break;
        }

        yield return ShowLine();
    }

    private IEnumerator ShowLine()
    {
        prologueText.text = lines[currentLine];

        yield return Fade(
            textGroup, 1f, fadeInDuration
        );

        continueGroup.alpha = 1f;
        canContinue = true;
    }

    private IEnumerator NextLine()
    {
        continueGroup.alpha = 0f;

        if (audioSource != null && nextSound != null)
        {
            audioSource.PlayOneShot(nextSound);
        }

        yield return Fade(
            textGroup, 0f, fadeOutDuration
        );

        currentLine++;

        if (currentLine >= lines.Length)
        {
            yield return new WaitForSecondsRealtime(
                finalDelay
            );

            SceneManager.LoadScene(nextScene);
        }
        else
        {
            yield return new WaitForSecondsRealtime(
                0.3f
            );

            yield return ShowLine();
        }
    }

    private IEnumerator Fade(
        CanvasGroup group,
        float targetAlpha,
        float duration)
    {
        float startAlpha = group.alpha;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(
                elapsed / duration
            );

            group.alpha = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                Mathf.SmoothStep(0f, 1f, t)
            );

            yield return null;
        }

        group.alpha = targetAlpha;
    }
}
