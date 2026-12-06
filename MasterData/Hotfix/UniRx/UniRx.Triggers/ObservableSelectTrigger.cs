using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UniRx.Triggers;

[DisallowMultipleComponent]
public class ObservableSelectTrigger : ObservableTriggerBase, IEventSystemHandler, ISelectHandler
{
	private Subject<BaseEventData> onSelect;

	void ISelectHandler.OnSelect(BaseEventData eventData)
	{
		if (onSelect != null)
		{
			onSelect.OnNext(eventData);
		}
	}

	public IObservable<BaseEventData> OnSelectAsObservable()
	{
		return onSelect ?? (onSelect = new Subject<BaseEventData>());
	}

	protected override void RaiseOnCompletedOnDestroy()
	{
		if (onSelect != null)
		{
			onSelect.OnCompleted();
		}
	}

	public ObservableSelectTrigger()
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
