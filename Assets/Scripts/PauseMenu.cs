using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private InputActionAsset inputAsset;
    [SerializeField] private GameObject pausePanel;

    private InputAction pauseAction;
    private bool isPaused;
    private float previousTimeScale = 1f;

    public bool IsPaused => isPaused;

    private void Awake()
    {
        if (inputAsset == null)
        {
            Debug.LogError("PauseMenu requires an InputActionAsset.", this);
            enabled = false;
            return;
        }

        InputActionMap gameplayMap = inputAsset.FindActionMap("Gameplay", false);
        if (gameplayMap == null)
        {
            Debug.LogError("The InputActionAsset must contain a Gameplay map.", this);
            enabled = false;
            return;
        }

        pauseAction = gameplayMap.FindAction("Pause", false);
        if (pauseAction == null)
        {
            Debug.LogError("The Gameplay map must contain a Pause action.", this);
            enabled = false;
            return;
        }

        if (pausePanel == null)
        {
            Debug.LogError("PauseMenu requires a pause panel GameObject.", this);
            enabled = false;
        }
    }

    // escape key pressed
    private void OnEnable()
    {
        if (pauseAction == null)
        {
            return;
        }

        pauseAction.performed += OnPausePerformed;
        pauseAction.Enable();
    }

    private void OnDisable()
    {
        if (pauseAction != null)
        {
            pauseAction.performed -= OnPausePerformed;
            pauseAction.Disable();
        }

        if (isPaused)
        {
            ResumeGame();
        }
    }

    private void OnPausePerformed(InputAction.CallbackContext context)
    {
        TogglePause();
    }

    public void TogglePause()
    {
        if (isPaused)
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }

    public void PauseGame()
    {
        if (isPaused)
        {
            return;
        }

        previousTimeScale = Time.timeScale;
        isPaused = true;
        Time.timeScale = 0f;
        pausePanel.SetActive(true);
    }

    public void ResumeGame()
    {
        if (!isPaused)
        {
            return;
        }

        Time.timeScale = previousTimeScale;
        isPaused = false;
        pausePanel.SetActive(false);
    }

    public void ResumeButton()
    {
        ResumeGame();
    }

    public void ResetButton()
    {
        ResumeGame();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
