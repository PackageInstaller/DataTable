using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UniRx.Triggers;

[DisallowMultipleComponent]
public class ObservableDeselectTrigger : ObservableTriggerBase, IEventSystemHandler, IDeselectHandler
{
	private Subject<BaseEventData> onDeselect;

	void IDeselectHandler.OnDeselect(BaseEventData eventData)
	{
		if (onDeselect != null)
		{
			onDeselect.OnNext(eventData);
		}
	}

	public IObservable<BaseEventData> OnDeselectAsObservable()
	{
		return onDeselect ?? (onDeselect = new Subject<BaseEventData>());
	}

	protected override void RaiseOnCompletedOnDestroy()
	{
		if (onDeselect != null)
		{
			onDeselect.OnCompleted();
		}
	}

	public ObservableDeselectTrigger()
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
