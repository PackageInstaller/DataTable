using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UniRx.Triggers;

[DisallowMultipleComponent]
public class ObservableDragTrigger : ObservableTriggerBase, IEventSystemHandler, IDragHandler
{
	private Subject<PointerEventData> onDrag;

	void IDragHandler.OnDrag(PointerEventData eventData)
	{
		if (onDrag != null)
		{
			onDrag.OnNext(eventData);
		}
	}

	public IObservable<PointerEventData> OnDragAsObservable()
	{
		return onDrag ?? (onDrag = new Subject<PointerEventData>());
	}

	protected override void RaiseOnCompletedOnDestroy()
	{
		if (onDrag != null)
		{
			onDrag.OnCompleted();
		}
	}

	public ObservableDragTrigger()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)(double)/*Error near IL_0003: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
