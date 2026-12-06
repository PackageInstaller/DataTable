using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UniRx.Triggers;

[DisallowMultipleComponent]
public class ObservableUpdateSelectedTrigger : ObservableTriggerBase, IEventSystemHandler, IUpdateSelectedHandler
{
	private Subject<BaseEventData> onUpdateSelected;

	void IUpdateSelectedHandler.OnUpdateSelected(BaseEventData eventData)
	{
		if (onUpdateSelected != null)
		{
			onUpdateSelected.OnNext(eventData);
		}
	}

	public IObservable<BaseEventData> OnUpdateSelectedAsObservable()
	{
		return onUpdateSelected ?? (onUpdateSelected = new Subject<BaseEventData>());
	}

	protected override void RaiseOnCompletedOnDestroy()
	{
		if (onUpdateSelected != null)
		{
			onUpdateSelected.OnCompleted();
		}
	}

	public ObservableUpdateSelectedTrigger()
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
