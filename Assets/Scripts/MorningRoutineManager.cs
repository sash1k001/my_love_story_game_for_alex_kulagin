using UnityEngine;

public class MorningRoutineManager : MonoBehaviour
{
    public static MorningRoutineManager I;

    [Header("Progress flags")]
    public bool gotFood;
    public bool kettleStarted;
    public bool kettleReady;
    public bool gotCups;
    public bool setTable;

    private void Awake()
    {
        I = this;
    }
}