using UnityEngine;
using UnityEngine.EventSystems;

public class CommandLineTooltipCanvasGroup : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public CanvasGroup helperWindow;

	public void OnPointerEnter(PointerEventData p1)
	{
		helperWindow.alpha = 1f;
	}

	public void OnPointerExit(PointerEventData p1)
	{
		helperWindow.alpha = 0f;
	}
}
