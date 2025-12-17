using UnityEngine;

public class FirstScenePoint : MonoBehaviour
{
    public enum PointType { LivingRoom, Kitchen, Bedroom }
    public PointType pointType;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        switch (pointType)
        {
            case PointType.LivingRoom:
                FirstSceneManager.Instance.visitedLivingRoom = true;
                break;
            case PointType.Kitchen:
                FirstSceneManager.Instance.visitedKitchen = true;
                break;
            case PointType.Bedroom:
                FirstSceneManager.Instance.visitedBedroom = true;
                break;
        }
    }
}