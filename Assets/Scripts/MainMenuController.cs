using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    public string firstSceneName = "SampleScene";

    public void PlayNewGame()
    {
        SaveSystem.ClearSave();
        Debug.Log("MainMenuController: PlayNewGame()");
        SceneManager.LoadScene(firstSceneName);
    }

    public void ContinueGame()
    {
        if (!SaveSystem.HasSave())
        {
            Debug.Log("Нет сохранения.");
            return;
        }

        SceneManager.LoadScene(SaveSystem.GetLastScene());
    }

    public void ExitGame()
    {
        Debug.Log("MainMenuController: ExitGame()");
        Application.Quit();
    }
}