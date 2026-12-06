using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UniRx.Triggers;

[DisallowMultipleComponent]
public class ObservableInitializePotentialDragTrigger : ObservableTriggerBase, IEventSystemHandler, IInitializePotentialDragHandler
{
	private Subject<PointerEventData> onInitializePotentialDrag;

	void IInitializePotentialDragHandler.OnInitializePotentialDrag(PointerEventData eventData)
	{
		if (onInitializePotentialDrag != null)
		{
			onInitializePotentialDrag.OnNext(eventData);
		}
	}

	public IObservable<PointerEventData> OnInitializePotentialDragAsObservable()
	{
		return onInitializePotentialDrag ?? (onInitializePotentialDrag = new Subject<PointerEventData>());
	}

	protected override void RaiseOnCompletedOnDestroy()
	{
		if (onInitializePotentialDrag != null)
		{
			onInitializePotentialDrag.OnCompleted();
		}
	}

	public ObservableInitializePotentialDragTrigger()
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
