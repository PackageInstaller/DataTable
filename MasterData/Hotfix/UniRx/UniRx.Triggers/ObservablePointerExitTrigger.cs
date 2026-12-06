using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UniRx.Triggers;

[DisallowMultipleComponent]
public class ObservablePointerExitTrigger : ObservableTriggerBase, IEventSystemHandler, IPointerExitHandler
{
	private Subject<PointerEventData> onPointerExit;

	void IPointerExitHandler.OnPointerExit(PointerEventData eventData)
	{
		if (onPointerExit != null)
		{
			onPointerExit.OnNext(eventData);
		}
	}

	public IObservable<PointerEventData> OnPointerExitAsObservable()
	{
		return onPointerExit ?? (onPointerExit = new Subject<PointerEventData>());
	}

	protected override void RaiseOnCompletedOnDestroy()
	{
		if (onPointerExit != null)
		{
			onPointerExit.OnCompleted();
		}
	}

	public ObservablePointerExitTrigger()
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
