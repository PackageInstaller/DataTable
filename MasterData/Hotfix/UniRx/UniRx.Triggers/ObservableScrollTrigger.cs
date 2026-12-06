using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UniRx.Triggers;

[DisallowMultipleComponent]
public class ObservableScrollTrigger : ObservableTriggerBase, IEventSystemHandler, IScrollHandler
{
	private Subject<PointerEventData> onScroll;

	void IScrollHandler.OnScroll(PointerEventData eventData)
	{
		if (onScroll != null)
		{
			onScroll.OnNext(eventData);
		}
	}

	public IObservable<PointerEventData> OnScrollAsObservable()
	{
		return onScroll ?? (onScroll = new Subject<PointerEventData>());
	}

	protected override void RaiseOnCompletedOnDestroy()
	{
		if (onScroll != null)
		{
			onScroll.OnCompleted();
		}
	}

	public ObservableScrollTrigger()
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
