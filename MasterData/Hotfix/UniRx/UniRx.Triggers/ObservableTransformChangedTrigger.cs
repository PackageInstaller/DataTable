using System;
using UnityEngine;

namespace UniRx.Triggers;

[DisallowMultipleComponent]
public class ObservableTransformChangedTrigger : ObservableTriggerBase
{
	private Subject<Unit> onBeforeTransformParentChanged;

	private Subject<Unit> onTransformParentChanged;

	private Subject<Unit> onTransformChildrenChanged;

	private void OnBeforeTransformParentChanged()
	{
		if (onBeforeTransformParentChanged != null)
		{
			onBeforeTransformParentChanged.OnNext(Unit.Default);
		}
	}

	public IObservable<Unit> OnBeforeTransformParentChangedAsObservable()
	{
		return onBeforeTransformParentChanged ?? (onBeforeTransformParentChanged = new Subject<Unit>());
	}

	private void OnTransformParentChanged()
	{
		if (onTransformParentChanged != null)
		{
			onTransformParentChanged.OnNext(Unit.Default);
		}
	}

	public IObservable<Unit> OnTransformParentChangedAsObservable()
	{
		return onTransformParentChanged ?? (onTransformParentChanged = new Subject<Unit>());
	}

	private void OnTransformChildrenChanged()
	{
		if (onTransformChildrenChanged != null)
		{
			onTransformChildrenChanged.OnNext(Unit.Default);
		}
	}

	public IObservable<Unit> OnTransformChildrenChangedAsObservable()
	{
		return onTransformChildrenChanged ?? (onTransformChildrenChanged = new Subject<Unit>());
	}

	protected override void RaiseOnCompletedOnDestroy()
	{
		if (onBeforeTransformParentChanged != null)
		{
			onBeforeTransformParentChanged.OnCompleted();
		}
		if (onTransformParentChanged != null)
		{
			onTransformParentChanged.OnCompleted();
		}
		if (onTransformChildrenChanged != null)
		{
			onTransformChildrenChanged.OnCompleted();
		}
	}

	public ObservableTransformChangedTrigger()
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
