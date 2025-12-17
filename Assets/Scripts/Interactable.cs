using UnityEngine;

public class Interactable : MonoBehaviour
{
    public enum Kind
    {
        FridgeGetFood,
        StoveStartKettle,
        CounterTakeCups,
        TableSetBreakfast
    }

    public Kind kind;

    [Header("Prompt")]
    public GameObject eIcon;

    [Header("Optional: objects to show/hide")]
    public GameObject objectToShow;
    public GameObject objectToHide; 

    private bool playerNearby;

    private void Update()
    {
        if (eIcon != null)
            eIcon.SetActive(playerNearby && IsAvailableNow());

        if (!playerNearby) return;

        if (Input.GetKeyDown(KeyCode.E) && IsAvailableNow())
        {
            DoAction();
        }
    }

    private bool IsAvailableNow()
    {
        var m = MorningRoutineManager.I;
        if (m == null) return false;

        switch (kind)
        {
            case Kind.FridgeGetFood:
                return !m.gotFood;

            case Kind.StoveStartKettle:
                return m.gotFood && !m.kettleStarted;

            case Kind.CounterTakeCups:
                return m.kettleReady && !m.gotCups;

            case Kind.TableSetBreakfast:
                return m.gotFood && m.gotCups && !m.setTable;
        }

        return false;
    }

    private void DoAction()
    {
        var m = MorningRoutineManager.I;

        switch (kind)
        {
            case Kind.FridgeGetFood:
                AudioManager.I?.PlayClick();
                m.gotFood = true;
                Debug.Log("Еда взята из холодильника.");
                break;

            case Kind.StoveStartKettle:
                AudioManager.I?.PlayClick();
                m.kettleStarted = true;
                Debug.Log("Чайник включён. Ждём 5 секунд...");
                StartCoroutine(KettleBoilRoutine());
                break;

            case Kind.CounterTakeCups:
                AudioManager.I?.PlayClick();
                m.gotCups = true;
                Debug.Log("Чашки забраны.");
                if (objectToHide != null) objectToHide.SetActive(false);
                break;

            case Kind.TableSetBreakfast:
                AudioManager.I?.PlayClick();
                m.setTable = true;
                Debug.Log("Завтрак сервирован на стол.");
                if (objectToShow != null) objectToShow.SetActive(true);
                break;
        }
    }

    private System.Collections.IEnumerator KettleBoilRoutine()
    {
        yield return new WaitForSeconds(5f);

        MorningRoutineManager.I.kettleReady = true;
        Debug.Log("Чайник готов! Появились чашки на столешнице.");

        if (objectToShow != null) objectToShow.SetActive(true);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerNearby = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerNearby = false;
    }
}