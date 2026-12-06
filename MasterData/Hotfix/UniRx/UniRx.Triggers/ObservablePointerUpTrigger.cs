using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UniRx.Triggers;

[DisallowMultipleComponent]
public class ObservablePointerUpTrigger : ObservableTriggerBase, IEventSystemHandler, IPointerUpHandler
{
	private Subject<PointerEventData> onPointerUp;

	void IPointerUpHandler.OnPointerUp(PointerEventData eventData)
	{
		if (onPointerUp != null)
		{
			onPointerUp.OnNext(eventData);
		}
	}

	public IObservable<PointerEventData> OnPointerUpAsObservable()
	{
		return onPointerUp ?? (onPointerUp = new Subject<PointerEventData>());
	}

	protected override void RaiseOnCompletedOnDestroy()
	{
		if (onPointerUp != null)
		{
			onPointerUp.OnCompleted();
		}
	}

	public ObservablePointerUpTrigger()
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
