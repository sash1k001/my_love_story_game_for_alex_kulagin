using UnityEngine;

public class MenuSpriteButton : MonoBehaviour
{
    public enum ActionType
    {
        PlayNewGame,
        ContinueGame,
        ExitApp,
        PauseToggle,
        Resume,
        ExitToMenu
    }

    public ActionType action;

    public void Click()
    {
        Debug.Log($"MenuSpriteButton click: {action} on {gameObject.name}");

        switch (action)
        {
            case ActionType.PlayNewGame:
                {
                    AudioManager.I?.PlayClick();
                    var mm = FindObjectOfType<MainMenuController>(true);
                    if (mm == null) { Debug.LogError("MainMenuController NOT FOUND (this should be in MainMenu scene)"); return; }
                    mm.PlayNewGame();
                    break;
                }

            case ActionType.ContinueGame:
                {
                    AudioManager.I?.PlayClick();
                    var mm = FindObjectOfType<MainMenuController>(true);
                    if (mm == null) { Debug.LogError("MainMenuController NOT FOUND (this should be in MainMenu scene)"); return; }
                    mm.ContinueGame();
                    break;
                }

            case ActionType.ExitApp:
                {
                    AudioManager.I?.PlayClick();
                    var mm = FindObjectOfType<MainMenuController>(true);
                    if (mm != null) mm.ExitGame();
                    else Application.Quit();
                    break;
                }

            case ActionType.PauseToggle:
                AudioManager.I?.PlayClick();
                if (PauseManager.I == null) { Debug.LogError("PauseManager NOT FOUND in this scene"); return; }
                PauseManager.I.TogglePause();
                break;

            case ActionType.Resume:
                AudioManager.I?.PlayClick();
                if (PauseManager.I == null) { Debug.LogError("PauseManager NOT FOUND in this scene"); return; }
                PauseManager.I.Resume();
                break;

            case ActionType.ExitToMenu:
                AudioManager.I?.PlayClick();
                if (PauseManager.I == null) { Debug.LogError("PauseManager NOT FOUND in this scene"); return; }
                PauseManager.I.ExitToMenu();
                break;
        }
    }
}