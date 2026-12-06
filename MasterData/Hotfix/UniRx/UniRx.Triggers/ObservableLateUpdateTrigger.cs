using System;
using UnityEngine;

namespace UniRx.Triggers;

[DisallowMultipleComponent]
public class ObservableLateUpdateTrigger : ObservableTriggerBase
{
	private Subject<Unit> lateUpdate;

	private void LateUpdate()
	{
		if (lateUpdate != null)
		{
			lateUpdate.OnNext(Unit.Default);
		}
	}

	public IObservable<Unit> LateUpdateAsObservable()
	{
		return lateUpdate ?? (lateUpdate = new Subject<Unit>());
	}

	protected override void RaiseOnCompletedOnDestroy()
	{
		if (lateUpdate != null)
		{
			lateUpdate.OnCompleted();
		}
	}

	public ObservableLateUpdateTrigger()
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
