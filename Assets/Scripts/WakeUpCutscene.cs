using UnityEngine;
using TMPro;
using System.Collections;

public class WakeUpCutscene : MonoBehaviour
{
    [Header("Lily")]
    public GameObject lilyPlayer;
    public GameObject lilyCutscene;
    public Animator lilyAnimator;
    public MonoBehaviour playerMovement;
    public Transform playerSpawnPoint;

    [Header("Camera")]
    public Camera mainCamera;
    public Transform cameraStartPoint;
    public Transform cameraEndPoint;
    public MonoBehaviour cameraFollow;

    [Header("Dialogue")]
    public CanvasGroup dialogueGroup;
    public float dialogueFadeDuration = 0.6f;
    public GameObject dialoguePanel;
    public TMP_Text dialogueText;

    [TextArea(2, 4)]
    public string[] lines =
    {
        "That dream again...",
        "Every time I wake up, I remember a little less.",
        "What am I forgetting...?",
        "...I should get back to work."
    };

    [Header("Timing")]
    public float initialDelay = 5f;
    public float cameraMoveDuration = 6f;
    public float sleepDelay = 2f;
    public float wakeDuration = 2f;
    public float sittingDelay = 1f;
    public float typingSpeed = 0.045f;
    public float finalDelay = 0.5f;

    private void Awake()
    {   Debug.Log("CUTSCENE: Awake started");
        // Lock player movement.
        if (playerMovement != null)
            playerMovement.enabled = false;

        // Hide playable Lily.
        lilyPlayer.SetActive(false);

        // Show cutscene Lily.
        lilyCutscene.SetActive(true);

        dialoguePanel.SetActive(false);

        // Disable camera follow.
        if (cameraFollow != null)
            cameraFollow.enabled = false;

        // Set initial camera position.
        mainCamera.transform.position =
            GetCameraPosition(cameraStartPoint);
    }
    
    private IEnumerator FadeDialogue(float targetAlpha)
{
    float startAlpha = dialogueGroup.alpha;
    float elapsed = 0f;

    while (elapsed < dialogueFadeDuration)
    {
        elapsed += Time.unscaledDeltaTime;

        float t = Mathf.Clamp01(
            elapsed / dialogueFadeDuration
        );

        dialogueGroup.alpha = Mathf.Lerp(
            startAlpha,
            targetAlpha,
            Mathf.SmoothStep(0f, 1f, t)
        );

        yield return null;
    }

    dialogueGroup.alpha = targetAlpha;
}


    private IEnumerator Start()
    { 
         Debug.Log("CUTSCENE: Start started"); 

        // Lily is sleeping.
        lilyAnimator.Play("Lily_Sleep");

        // Wait for the scene fade-in.
        yield return new WaitForSecondsRealtime(
            initialDelay
        );

        // Move camera from bottom to top.
        yield return MoveCamera(
            cameraEndPoint,
            cameraMoveDuration
        );

        // Pause near the sofa.
        yield return new WaitForSecondsRealtime(
            sleepDelay
        );

        // Play waking animation.
        lilyAnimator.Play("Lily_WakeUp", 0, 0f);

        yield return new WaitForSecondsRealtime(
            wakeDuration
        );

        // Switch to sitting sprite.
        lilyAnimator.Play("Lily_Sitting", 0, 0f);

        yield return new WaitForSecondsRealtime(
            sittingDelay
        );

        // Start dialogue.
        yield return ShowDialogue();

        yield return new WaitForSecondsRealtime(
            finalDelay
        );

        

        // End cutscene.
        EndCutscene();
    }

    private Vector3 GetCameraPosition(Transform point)
    {
        return new Vector3(
            point.position.x,
            point.position.y,
            mainCamera.transform.position.z
        );
    }

    private IEnumerator MoveCamera(
        Transform target,
        float duration)
    {
        Vector3 start =
            mainCamera.transform.position;

        Vector3 end =
            GetCameraPosition(target);

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(
                elapsed / duration
            );

            t = Mathf.SmoothStep(0f, 1f, t);

            mainCamera.transform.position =
                Vector3.Lerp(start, end, t);

            yield return null;
        }

        mainCamera.transform.position = end;
    }

    private bool ContinuePressed()
    {
        return Input.GetMouseButtonDown(0)
            || Input.GetKeyDown(KeyCode.Space)
            || Input.GetKeyDown(KeyCode.Return);
    }

    private IEnumerator ShowDialogue()
    {   dialogueGroup.alpha = 0f;
dialogueText.text = "";
dialogueText.gameObject.SetActive(true);
dialogueText.enabled = true;

dialoguePanel.SetActive(true);

yield return FadeDialogue(1f); 
        dialoguePanel.SetActive(true);

        foreach (string line in lines)
        {
            dialogueText.text = line;
            dialogueText.maxVisibleCharacters = 0;
            dialogueText.ForceMeshUpdate();

            int count =
                dialogueText.textInfo.characterCount;

            float timer = 0f;
            int visible = 0;

            while (visible < count)
            {
                if (ContinuePressed())
                {
                    dialogueText.maxVisibleCharacters =
                        count;
                    break;
                }

                timer += Time.unscaledDeltaTime;

                if (timer >= Mathf.Max(typingSpeed, 0.001f))
                {
                    timer = 0f;
                    visible++;

                    dialogueText.maxVisibleCharacters =
                        visible;
                }

                yield return null;
            }

            dialogueText.maxVisibleCharacters = count;

            yield return null;

            yield return new WaitUntil(
                () => ContinuePressed()
            );

            yield return null;
        }

        yield return FadeDialogue(0f);
dialoguePanel.SetActive(false);
    }

    private void EndCutscene()
    {
        // Position playable Lily near the sofa.
        lilyPlayer.transform.position =
            playerSpawnPoint.position;

        // Hide cutscene character.
        lilyCutscene.SetActive(false);

        // Activate playable character.
        lilyPlayer.SetActive(true);

        // Unlock movement.
        if (playerMovement != null)
            playerMovement.enabled = true;

        // Restore camera follow.
        if (cameraFollow != null)
            cameraFollow.enabled = true;
    }
}
