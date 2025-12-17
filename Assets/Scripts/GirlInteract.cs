using UnityEngine;
using UnityEngine.Events;

public class GirlInteract : MonoBehaviour
{
    public GameObject eIcon;
    public GirlEmotionController emotion;

    [Header("Scene logic")]
    public GirlSceneLogic sceneLogic;

    private bool isPlayerNearby = false;

    void Update()
    {
        if (eIcon != null)
        {
            bool showE = isPlayerNearby && (emotion == null || !emotion.isEmotionActive);
            eIcon.SetActive(showE);
        }

        if (isPlayerNearby && Input.GetKeyDown(KeyCode.E))
        {
            if (emotion != null && emotion.isEmotionActive) return;

            if (sceneLogic != null)
                sceneLogic.OnGirlInteract();
            else
                Debug.LogWarning("sceneLogic Õ≈ œ–»—¬Œ≈Õ ‚ GirlInteract!");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            isPlayerNearby = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNearby = false;
        }
    }
}