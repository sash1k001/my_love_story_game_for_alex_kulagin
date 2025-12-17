using UnityEngine;

public class SaveSystem
{
    private const string LastSceneKey = "LastScene";

    public static bool HasSave() => PlayerPrefs.HasKey(LastSceneKey);

    public static string GetLastScene() => PlayerPrefs.GetString(LastSceneKey, "");

    public static void SetLastScene(string sceneName)
    {
        PlayerPrefs.SetString(LastSceneKey, sceneName);
        PlayerPrefs.Save();
    }

    public static void ClearSave()
    {
        PlayerPrefs.DeleteKey(LastSceneKey);
        PlayerPrefs.Save();
    }
}