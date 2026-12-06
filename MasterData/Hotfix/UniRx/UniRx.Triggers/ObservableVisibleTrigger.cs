using System;
using UnityEngine;

namespace UniRx.Triggers;

[DisallowMultipleComponent]
public class ObservableVisibleTrigger : ObservableTriggerBase
{
	private Subject<Unit> onBecameInvisible;

	private Subject<Unit> onBecameVisible;

	private void OnBecameInvisible()
	{
		if (onBecameInvisible != null)
		{
			onBecameInvisible.OnNext(Unit.Default);
		}
	}

	public IObservable<Unit> OnBecameInvisibleAsObservable()
	{
		return onBecameInvisible ?? (onBecameInvisible = new Subject<Unit>());
	}

	private void OnBecameVisible()
	{
		if (onBecameVisible != null)
		{
			onBecameVisible.OnNext(Unit.Default);
		}
	}

	public IObservable<Unit> OnBecameVisibleAsObservable()
	{
		return onBecameVisible ?? (onBecameVisible = new Subject<Unit>());
	}

	protected override void RaiseOnCompletedOnDestroy()
	{
		if (onBecameInvisible != null)
		{
			onBecameInvisible.OnCompleted();
		}
		if (onBecameVisible != null)
		{
			onBecameVisible.OnCompleted();
		}
	}

	public ObservableVisibleTrigger()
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
