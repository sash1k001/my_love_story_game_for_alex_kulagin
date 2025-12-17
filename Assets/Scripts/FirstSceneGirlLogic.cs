using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FirstSceneGirlLogic : GirlSceneLogic
{
    public GirlEmotionController emotion;
    public string nextSceneName = "MorningRoutine";

    private void Awake()
    {
        if (emotion == null) emotion = GetComponent<GirlEmotionController>();
    }

    public override void OnGirlInteract()
    {
        if (emotion == null) return;

        if (FirstSceneManager.Instance != null && FirstSceneManager.Instance.AllVisited)
        {
            AudioManager.I?.PlaySuccess();
            emotion.Show(GirlEmotionType.Heart, 5f);
            SaveSystem.SetLastScene("MorningRoutine");
            StartCoroutine(LoadAfterDelay(2f, nextSceneName));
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