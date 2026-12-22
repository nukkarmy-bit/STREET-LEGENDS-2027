using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class HoldButton : MonoBehaviour, IPointerUpHandler, IPointerExitHandler
{
    public UnityEvent onRelease = new UnityEvent();
    public void OnPointerUp(PointerEventData eventData) { onRelease.Invoke(); }
    public void OnPointerExit(PointerEventData eventData) { onRelease.Invoke(); }
}
