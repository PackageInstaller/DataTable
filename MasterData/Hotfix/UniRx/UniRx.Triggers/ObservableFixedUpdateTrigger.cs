using System;
using UnityEngine;

namespace UniRx.Triggers;

[DisallowMultipleComponent]
public class ObservableFixedUpdateTrigger : ObservableTriggerBase
{
	private Subject<Unit> fixedUpdate;

	private void FixedUpdate()
	{
		if (fixedUpdate != null)
		{
			fixedUpdate.OnNext(Unit.Default);
		}
	}

	public IObservable<Unit> FixedUpdateAsObservable()
	{
		return fixedUpdate ?? (fixedUpdate = new Subject<Unit>());
	}

	protected override void RaiseOnCompletedOnDestroy()
	{
		if (fixedUpdate != null)
		{
			fixedUpdate.OnCompleted();
		}
	}

	public ObservableFixedUpdateTrigger()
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
