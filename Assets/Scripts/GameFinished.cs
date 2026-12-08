using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Outlast-style "game finished" screen.
// When an object tagged "Player" enters this trigger, the screen fades to black,
// a distressed red title flickers in, then you can press R to restart or Q to quit.
//
// SETUP:
//   1. Put this script on an empty GameObject with a Collider (tick "Is Trigger").
//   2. Make sure your player has the tag "Player" and a CharacterController or Rigidbody
//      (Unity needs one of them for trigger events to fire).
//   3. Optional: drag an AudioClip into "Sting Sound" (a low drone or heartbeat works great).
// The UI is built by the script itself, nothing else to assign.
[RequireComponent(typeof(Collider))]
public class GameFinished : MonoBehaviour
{
    [Header("Trigger")]
    [SerializeField] private string playerTag = "Player";

    [Header("Text")]
    [SerializeField] private string title = "GAME FINISHED";
    [SerializeField] private string subtitle = "You survived... for now.";
    [SerializeField] private string prompt = "[R] Restart     [Q] Quit";
    [SerializeField] private Color titleColor = new Color(0.65f, 0.02f, 0.02f);
    [SerializeField] private Color subtitleColor = new Color(0.8f, 0.8f, 0.8f);

    [Header("Timing (seconds)")]
    [SerializeField] private float fadeToBlackTime = 2.5f;
    [SerializeField] private float delayBeforeTitle = 1f;
    [SerializeField] private float delayBeforePrompt = 2.5f;

    [Header("Audio (optional)")]
    //[SerializeField] private AudioClip stingSound;
    [Range(0f, 1f)][SerializeField] private float stingVolume = 1f;

    private bool triggered;
    private Image blackScreen;
    private Text titleText;
    private Text subtitleText;
    private Text promptText;

    private void Reset()
    {
        // Make the collider a trigger automatically when the script is added.
        Collider c = GetComponent<Collider>();
        if (c != null) c.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (triggered) return;
        if (!other.CompareTag(playerTag)) return;

        triggered = true;
        StartCoroutine(EndSequence());
    }

    private IEnumerator EndSequence()
    {
        BuildUI();

        //if (stingSound != null)
        //    AudioSource.PlayClipAtPoint(stingSound, Camera.main != null ? Camera.main.transform.position : transform.position, stingVolume);

        // 1. Slow fade to black.
        float t = 0f;
        while (t < fadeToBlackTime)
        {
            t += Time.unscaledDeltaTime;
            SetAlpha(blackScreen, Mathf.Clamp01(t / fadeToBlackTime));
            yield return null;
        }
        SetAlpha(blackScreen, 1f);

        // Freeze the game and free the mouse.
        Time.timeScale = 0f;
        AudioListener.pause = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        yield return new WaitForSecondsRealtime(delayBeforeTitle);

        // 2. Title flickers in like a dying light.
        titleText.gameObject.SetActive(true);
        for (int i = 0; i < 14; i++)
        {
            SetAlpha(titleText, Random.value > 0.5f ? Random.Range(0.3f, 1f) : 0f);
            yield return new WaitForSecondsRealtime(Random.Range(0.03f, 0.12f));
        }
        SetAlpha(titleText, 1f);

        yield return new WaitForSecondsRealtime(0.8f);
        subtitleText.gameObject.SetActive(true);
        yield return FadeText(subtitleText, 1.5f);

        yield return new WaitForSecondsRealtime(delayBeforePrompt);
        promptText.gameObject.SetActive(true);
        yield return FadeText(promptText, 1f);

        // 3. Wait for the player's choice, with a faint creepy flicker on the title.
        while (true)
        {
            if (Random.value < 0.03f)
            {
                SetAlpha(titleText, Random.Range(0.4f, 0.8f));
            }
            else
            {
                SetAlpha(titleText, Mathf.Lerp(titleText.color.a, 1f, 0.3f));
            }

            if (RestartPressed()) { Restart(); yield break; }
            if (QuitPressed()) { Quit(); yield break; }
            yield return null;
        }
    }

    // ------------------------------------------------------------- UI BUILDING
    private void BuildUI()
    {
        GameObject canvasObj = new GameObject("GameFinishedCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

        // Full-screen black.
        blackScreen = CreateImage(canvasObj.transform, "BlackScreen", Color.black);
        SetAlpha(blackScreen, 0f);

        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        titleText = CreateText(canvasObj.transform, "Title", title, font, 110, titleColor,
                               new Vector2(0f, 90f), FontStyle.Bold);
        subtitleText = CreateText(canvasObj.transform, "Subtitle", subtitle, font, 42, subtitleColor,
                                  new Vector2(0f, -40f), FontStyle.Italic);
        promptText = CreateText(canvasObj.transform, "Prompt", prompt, font, 32, new Color(0.55f, 0.55f, 0.55f),
                                new Vector2(0f, -300f), FontStyle.Normal);

        titleText.gameObject.SetActive(false);
        subtitleText.gameObject.SetActive(false);
        promptText.gameObject.SetActive(false);
        SetAlpha(subtitleText, 0f);
        SetAlpha(promptText, 0f);
    }

    private Image CreateImage(Transform parent, string name, Color color)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        Image img = go.AddComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
        RectTransform rt = img.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        return img;
    }

    private Text CreateText(Transform parent, string name, string content, Font font, int size,
                            Color color, Vector2 offset, FontStyle style)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        Text txt = go.AddComponent<Text>();
        txt.text = content;
        txt.font = font;
        txt.fontSize = size;
        txt.fontStyle = style;
        txt.color = color;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.raycastTarget = false;
        txt.horizontalOverflow = HorizontalWrapMode.Overflow;
        txt.verticalOverflow = VerticalWrapMode.Overflow;

        RectTransform rt = txt.rectTransform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(1600f, 200f);
        rt.anchoredPosition = offset;
        return txt;
    }

    // ------------------------------------------------------------- HELPERS
    private IEnumerator FadeText(Text txt, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            SetAlpha(txt, Mathf.Clamp01(t / duration));
            yield return null;
        }
        SetAlpha(txt, 1f);
    }

    private static void SetAlpha(Graphic g, float a)
    {
        Color c = g.color;
        c.a = a;
        g.color = c;
    }

    private bool RestartPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.R);
#endif
    }

    private bool QuitPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Q);
#endif
    }

    private void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void Quit()
    {
        //Time.timeScale = 1f;
        //SceneManager.LoadScene("Menu"); // À ajouter
    }
}