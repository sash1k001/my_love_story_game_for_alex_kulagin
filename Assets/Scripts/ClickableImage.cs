using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class ClickableImage : MonoBehaviour
{
    public UnityEvent onClick;

    public void Click()
    {
        onClick?.Invoke();
    }
}