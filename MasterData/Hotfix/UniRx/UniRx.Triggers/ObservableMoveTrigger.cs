using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UniRx.Triggers;

[DisallowMultipleComponent]
public class ObservableMoveTrigger : ObservableTriggerBase, IEventSystemHandler, IMoveHandler
{
	private Subject<AxisEventData> onMove;

	void IMoveHandler.OnMove(AxisEventData eventData)
	{
		if (onMove != null)
		{
			onMove.OnNext(eventData);
		}
	}

	public IObservable<AxisEventData> OnMoveAsObservable()
	{
		return onMove ?? (onMove = new Subject<AxisEventData>());
	}

	protected override void RaiseOnCompletedOnDestroy()
	{
		if (onMove != null)
		{
			onMove.OnCompleted();
		}
	}

	public ObservableMoveTrigger()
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
