using System;
using UnityEngine;

namespace UniRx.Triggers;

[DisallowMultipleComponent]
public class ObservableAnimatorTrigger : ObservableTriggerBase
{
	private Subject<int> onAnimatorIK;

	private Subject<Unit> onAnimatorMove;

	private void OnAnimatorIK(int layerIndex)
	{
		if (onAnimatorIK != null)
		{
			onAnimatorIK.OnNext(layerIndex);
		}
	}

	public IObservable<int> OnAnimatorIKAsObservable()
	{
		return onAnimatorIK ?? (onAnimatorIK = new Subject<int>());
	}

	private void OnAnimatorMove()
	{
		if (onAnimatorMove != null)
		{
			onAnimatorMove.OnNext(Unit.Default);
		}
	}

	public IObservable<Unit> OnAnimatorMoveAsObservable()
	{
		return onAnimatorMove ?? (onAnimatorMove = new Subject<Unit>());
	}

	protected override void RaiseOnCompletedOnDestroy()
	{
		if (onAnimatorIK != null)
		{
			onAnimatorIK.OnCompleted();
		}
		if (onAnimatorMove != null)
		{
			onAnimatorMove.OnCompleted();
		}
	}

	public ObservableAnimatorTrigger()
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
