using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

public class CrosswordPointDescComponent : PointDescComponent
{
	public override void OnPointerUp(PointerEventData _1)
	{
		PassEvent(_1, ExecuteEvents.pointerUpHandler);
		PassEvent(_1, ExecuteEvents.pointerExitHandler);
	}
}
