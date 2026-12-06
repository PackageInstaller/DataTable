using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UniRx.Triggers;

[DisallowMultipleComponent]
public class ObservablePointerDownTrigger : ObservableTriggerBase, IEventSystemHandler, IPointerDownHandler
{
	private Subject<PointerEventData> onPointerDown;

	void IPointerDownHandler.OnPointerDown(PointerEventData eventData)
	{
		if (onPointerDown != null)
		{
			onPointerDown.OnNext(eventData);
		}
	}

	public IObservable<PointerEventData> OnPointerDownAsObservable()
	{
		return onPointerDown ?? (onPointerDown = new Subject<PointerEventData>());
	}

	protected override void RaiseOnCompletedOnDestroy()
	{
		if (onPointerDown != null)
		{
			onPointerDown.OnCompleted();
		}
	}

	public ObservablePointerDownTrigger()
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
