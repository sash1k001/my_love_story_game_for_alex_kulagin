using UnityEngine;

public class FirstSceneManager : MonoBehaviour
{
    public static FirstSceneManager Instance;

    public bool visitedLivingRoom;
    public bool visitedKitchen;
    public bool visitedBedroom;

    public bool AllVisited =>
        visitedLivingRoom && visitedKitchen && visitedBedroom;

    private void Awake()
    {
        Instance = this;
    }
}