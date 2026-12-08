using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// GAME OVER SCREEN: put this on the GameOver panel (it needs a CanvasGroup).
// Call GameOverUI.instance.Show() when the player dies.
//   [R] reloads the current scene
//   [Q] loads the menu scene
[RequireComponent(typeof(CanvasGroup))]
public class GameOverUI : MonoBehaviour
{
    public static GameOverUI instance;

    [SerializeField] private float fadeDuration = 1.5f;
    [SerializeField] private string menuScene = "MenuScene";
    [Tooltip("Freeze the game (enemies, player) once the screen appears.")]
    [SerializeField] private bool pauseGame = true;

    private CanvasGroup group;
    private bool shown;
    private bool canPressKeys;

    private void Awake()
    {
        instance = this;
        group = GetComponent<CanvasGroup>();

        // Hidden at start, and doesn't block clicks.
        group.alpha = 0f;
        group.interactable = false;
        group.blocksRaycasts = false;
    }

    public void Show()
    {
        if (shown) return;
        shown = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        StartCoroutine(FadeIn());
        Debug.Log("GAME OVER!");
    }

    private IEnumerator FadeIn()
    {
        group.blocksRaycasts = true;

        // Unscaled time: the fade still works while the game is paused.
        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.unscaledDeltaTime;
            group.alpha = Mathf.Clamp01(t / fadeDuration);
            yield return null;
        }

        group.alpha = 1f;
        group.interactable = true;
        canPressKeys = true;
        if (pauseGame) Time.timeScale = 0f;
    }

    private void Update()
    {
        if (!canPressKeys) return;

        if (RetryPressed()) Retry();
        else if (QuitPressed()) Quit();
    }

    public void Retry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Quit()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuScene);
    }

    private bool RetryPressed()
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
}