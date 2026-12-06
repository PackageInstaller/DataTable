using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UniRx.Triggers;

[DisallowMultipleComponent]
public class ObservableCancelTrigger : ObservableTriggerBase, IEventSystemHandler, ICancelHandler
{
	private Subject<BaseEventData> onCancel;

	void ICancelHandler.OnCancel(BaseEventData eventData)
	{
		if (onCancel != null)
		{
			onCancel.OnNext(eventData);
		}
	}

	public IObservable<BaseEventData> OnCancelAsObservable()
	{
		return onCancel ?? (onCancel = new Subject<BaseEventData>());
	}

	protected override void RaiseOnCompletedOnDestroy()
	{
		if (onCancel != null)
		{
			onCancel.OnCompleted();
		}
	}

	public ObservableCancelTrigger()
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
