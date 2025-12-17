using UnityEngine;
using UnityEngine.SceneManagement;

public class MorningRoutineGirlLogic : GirlSceneLogic
{
    public GirlEmotionController emotion;
    public string menuSceneName = "GameMenu";

    private void Awake()
    {
        if (emotion == null) emotion = GetComponent<GirlEmotionController>();
    }

    public override void OnGirlInteract()
    {
        if (emotion == null) return;

        if (MorningRoutineManager.I != null && MorningRoutineManager.I.setTable)
        {
            AudioManager.I?.PlaySuccess();
            emotion.Show(GirlEmotionType.Heart, 5f);
            SaveSystem.ClearSave();
            StartCoroutine(LoadAfterDelay(2f, menuSceneName));
        }
        else
            emotion.Show(GirlEmotionType.Confused, 2f);
    }

    private System.Collections.IEnumerator LoadAfterDelay(float seconds, string sceneName)
    {
        yield return new WaitForSeconds(seconds);
        SceneManager.LoadScene(sceneName);
    }
}