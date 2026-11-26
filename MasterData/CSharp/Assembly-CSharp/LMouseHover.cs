using UnityEngine;
using UnityEngine.EventSystems;

public class LMouseHover : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	[SerializeField]
	private CanvasGroup m_tooltip;

	public void OnPointerEnter(PointerEventData eventData)
	{
		m_tooltip.alpha = 1f;
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		m_tooltip.alpha = 0f;
	}
}
