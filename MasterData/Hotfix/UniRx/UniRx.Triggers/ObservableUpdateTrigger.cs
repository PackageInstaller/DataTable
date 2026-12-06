using System;
using UnityEngine;

namespace UniRx.Triggers;

[DisallowMultipleComponent]
public class ObservableUpdateTrigger : ObservableTriggerBase
{
	private Subject<Unit> update;

	private void Update()
	{
		if (update != null)
		{
			update.OnNext(Unit.Default);
		}
	}

	public IObservable<Unit> UpdateAsObservable()
	{
		return update ?? (update = new Subject<Unit>());
	}

	protected override void RaiseOnCompletedOnDestroy()
	{
		if (update != null)
		{
			update.OnCompleted();
		}
	}

	public ObservableUpdateTrigger()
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
