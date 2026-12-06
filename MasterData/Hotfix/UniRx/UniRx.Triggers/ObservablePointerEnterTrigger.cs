using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UniRx.Triggers;

[DisallowMultipleComponent]
public class ObservablePointerEnterTrigger : ObservableTriggerBase, IEventSystemHandler, IPointerEnterHandler
{
	private Subject<PointerEventData> onPointerEnter;

	void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData)
	{
		if (onPointerEnter != null)
		{
			onPointerEnter.OnNext(eventData);
		}
	}

	public IObservable<PointerEventData> OnPointerEnterAsObservable()
	{
		return onPointerEnter ?? (onPointerEnter = new Subject<PointerEventData>());
	}

	protected override void RaiseOnCompletedOnDestroy()
	{
		if (onPointerEnter != null)
		{
			onPointerEnter.OnCompleted();
		}
	}

	public ObservablePointerEnterTrigger()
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
