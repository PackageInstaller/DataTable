using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UniRx.Triggers;

[DisallowMultipleComponent]
public class ObservableDropTrigger : ObservableTriggerBase, IEventSystemHandler, IDropHandler
{
	private Subject<PointerEventData> onDrop;

	void IDropHandler.OnDrop(PointerEventData eventData)
	{
		if (onDrop != null)
		{
			onDrop.OnNext(eventData);
		}
	}

	public IObservable<PointerEventData> OnDropAsObservable()
	{
		return onDrop ?? (onDrop = new Subject<PointerEventData>());
	}

	protected override void RaiseOnCompletedOnDestroy()
	{
		if (onDrop != null)
		{
			onDrop.OnCompleted();
		}
	}

	public ObservableDropTrigger()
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
