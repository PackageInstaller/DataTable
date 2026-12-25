using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

public class CrosswordPointDescComponent : PointDescComponent
{
	public override void OnPointerUp(PointerEventData p1)
	{
		PassEvent(p1, ExecuteEvents.pointerUpHandler);
		PassEvent(p1, ExecuteEvents.pointerExitHandler);
	}
}
