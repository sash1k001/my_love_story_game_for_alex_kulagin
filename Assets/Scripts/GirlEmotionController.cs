using UnityEngine;

public enum GirlEmotionType
{
    Heart,
    Confused
}

public class GirlEmotionController : MonoBehaviour
{
    public SpriteRenderer iconRenderer;

    [Header("Спрайты эмоциий")]
    public Sprite heartSprite;
    public Sprite confusedSprite;

    [HideInInspector] public bool isEmotionActive = false;
    
    public void Show(GirlEmotionType type, float durationSeconds)
    {
        if (isEmotionActive) return;

        Sprite sprite = null;
        switch (type)
        {
            case GirlEmotionType.Heart:
                sprite = heartSprite;
                break;
            case GirlEmotionType.Confused:
                sprite = confusedSprite;
                break;
        }

        if (sprite == null || iconRenderer == null)
            return;

        iconRenderer.sprite = sprite;
        iconRenderer.gameObject.SetActive(true);
        isEmotionActive = true;

        StopAllCoroutines();
        StartCoroutine(HideAfterDelay(durationSeconds));
    }

    private System.Collections.IEnumerator HideAfterDelay(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        iconRenderer.gameObject.SetActive(false);
        isEmotionActive = false;
    }

    public void HideNow()
    {
        if (iconRenderer == null) return;
        iconRenderer.gameObject.SetActive(false);
        isEmotionActive = false;
        StopAllCoroutines();
    }
}