using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    public static PauseManager I;

    [Header("Pause UI")]
    public GameObject continueButton;
    public GameObject exitButton;

    private bool isPaused = false;

    private void Awake()
    {
        if (I == null) I = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        HidePauseUI();
    }

    public void TogglePause()
    {
        if (isPaused) Resume();
        else Pause();
    }

    public void Pause()
    {
        isPaused = true;
        Time.timeScale = 0f;

        continueButton.SetActive(true);
        exitButton.SetActive(true);
    }

    public void Resume()
    {
        isPaused = false;
        Time.timeScale = 1f;

        HidePauseUI();
    }

    public void ExitToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("GameMenu");
    }

    private void HidePauseUI()
    {
        continueButton.SetActive(false);
        exitButton.SetActive(false);
    }
}