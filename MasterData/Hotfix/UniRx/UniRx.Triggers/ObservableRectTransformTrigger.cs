using System;
using UnityEngine;

namespace UniRx.Triggers;

[DisallowMultipleComponent]
public class ObservableRectTransformTrigger : ObservableTriggerBase
{
	private Subject<Unit> onRectTransformDimensionsChange;

	private Subject<Unit> onRectTransformRemoved;

	private void OnRectTransformDimensionsChange()
	{
		if (onRectTransformDimensionsChange != null)
		{
			onRectTransformDimensionsChange.OnNext(Unit.Default);
		}
	}

	public IObservable<Unit> OnRectTransformDimensionsChangeAsObservable()
	{
		return onRectTransformDimensionsChange ?? (onRectTransformDimensionsChange = new Subject<Unit>());
	}

	private void OnRectTransformRemoved()
	{
		if (onRectTransformRemoved != null)
		{
			onRectTransformRemoved.OnNext(Unit.Default);
		}
	}

	public IObservable<Unit> OnRectTransformRemovedAsObservable()
	{
		return onRectTransformRemoved ?? (onRectTransformRemoved = new Subject<Unit>());
	}

	protected override void RaiseOnCompletedOnDestroy()
	{
		if (onRectTransformDimensionsChange != null)
		{
			onRectTransformDimensionsChange.OnCompleted();
		}
		if (onRectTransformRemoved != null)
		{
			onRectTransformRemoved.OnCompleted();
		}
	}

	public ObservableRectTransformTrigger()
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
