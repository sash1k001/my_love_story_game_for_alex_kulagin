using UnityEngine;

public class SpriteClickRaycaster : MonoBehaviour
{
    public Camera cam;

    private void Awake()
    {
        if (cam == null) cam = Camera.main;
    }

    private void Update()
    {
        if (!Input.GetMouseButtonDown(0)) return;

        Vector3 mouseWorld = cam.ScreenToWorldPoint(Input.mousePosition);
        Vector2 p = new Vector2(mouseWorld.x, mouseWorld.y);

        RaycastHit2D hit = Physics2D.Raycast(p, Vector2.zero);

        if (hit.collider == null)
        {
            Debug.Log("Click: hit nothing");
            return;
        }

        Debug.Log("Click hit: " + hit.collider.name);

        var btn = hit.collider.GetComponent<MenuSpriteButton>();
        if (btn != null)
        {
            btn.Click();
        }
        else
        {
            Debug.Log("No SpriteButton on " + hit.collider.name);
        }
    }
}
