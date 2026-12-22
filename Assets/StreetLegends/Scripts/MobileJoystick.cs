using UnityEngine;
using UnityEngine.EventSystems;

public class MobileJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public FootballPlayerController player;
    public float radius = 85f;
    private RectTransform rect;

    void Awake() { rect = GetComponent<RectTransform>(); }
    public void OnPointerDown(PointerEventData eventData) { OnDrag(eventData); }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 local;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rect, eventData.position, eventData.pressEventCamera, out local);
        Vector2 input = Vector2.ClampMagnitude(local / radius, 1f);
        if (player != null) player.SetMoveInput(input);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (player != null) player.SetMoveInput(Vector2.zero);
    }
}
