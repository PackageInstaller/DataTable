using System;
using UnityEngine;

namespace UniRx.Triggers;

[DisallowMultipleComponent]
public class ObservableCanvasGroupChangedTrigger : ObservableTriggerBase
{
	private Subject<Unit> onCanvasGroupChanged;

	private void OnCanvasGroupChanged()
	{
		if (onCanvasGroupChanged != null)
		{
			onCanvasGroupChanged.OnNext(Unit.Default);
		}
	}

	public IObservable<Unit> OnCanvasGroupChangedAsObservable()
	{
		return onCanvasGroupChanged ?? (onCanvasGroupChanged = new Subject<Unit>());
	}

	protected override void RaiseOnCompletedOnDestroy()
	{
		if (onCanvasGroupChanged != null)
		{
			onCanvasGroupChanged.OnCompleted();
		}
	}

	public ObservableCanvasGroupChangedTrigger()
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
