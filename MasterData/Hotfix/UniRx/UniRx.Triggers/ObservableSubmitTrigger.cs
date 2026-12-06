using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UniRx.Triggers;

[DisallowMultipleComponent]
public class ObservableSubmitTrigger : ObservableTriggerBase, IEventSystemHandler, ISubmitHandler
{
	private Subject<BaseEventData> onSubmit;

	void ISubmitHandler.OnSubmit(BaseEventData eventData)
	{
		if (onSubmit != null)
		{
			onSubmit.OnNext(eventData);
		}
	}

	public IObservable<BaseEventData> OnSubmitAsObservable()
	{
		return onSubmit ?? (onSubmit = new Subject<BaseEventData>());
	}

	protected override void RaiseOnCompletedOnDestroy()
	{
		if (onSubmit != null)
		{
			onSubmit.OnCompleted();
		}
	}

	public ObservableSubmitTrigger()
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
