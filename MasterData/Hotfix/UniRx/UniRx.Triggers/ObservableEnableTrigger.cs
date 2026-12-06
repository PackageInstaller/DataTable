using System;
using UnityEngine;

namespace UniRx.Triggers;

[DisallowMultipleComponent]
public class ObservableEnableTrigger : ObservableTriggerBase
{
	private Subject<Unit> onEnable;

	private Subject<Unit> onDisable;

	private void OnEnable()
	{
		if (onEnable != null)
		{
			onEnable.OnNext(Unit.Default);
		}
	}

	public IObservable<Unit> OnEnableAsObservable()
	{
		return onEnable ?? (onEnable = new Subject<Unit>());
	}

	private void OnDisable()
	{
		if (onDisable != null)
		{
			onDisable.OnNext(Unit.Default);
		}
	}

	public IObservable<Unit> OnDisableAsObservable()
	{
		return onDisable ?? (onDisable = new Subject<Unit>());
	}

	protected override void RaiseOnCompletedOnDestroy()
	{
		if (onEnable != null)
		{
			onEnable.OnCompleted();
		}
		if (onDisable != null)
		{
			onDisable.OnCompleted();
		}
	}

	public ObservableEnableTrigger()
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
