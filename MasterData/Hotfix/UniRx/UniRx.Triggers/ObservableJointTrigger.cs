using System;
using UnityEngine;

namespace UniRx.Triggers;

[DisallowMultipleComponent]
public class ObservableJointTrigger : ObservableTriggerBase
{
	private Subject<float> onJointBreak;

	private Subject<Joint2D> onJointBreak2D;

	private void OnJointBreak(float breakForce)
	{
		if (onJointBreak != null)
		{
			onJointBreak.OnNext(breakForce);
		}
	}

	public IObservable<float> OnJointBreakAsObservable()
	{
		return onJointBreak ?? (onJointBreak = new Subject<float>());
	}

	private void OnJointBreak2D(Joint2D brokenJoint)
	{
		if (onJointBreak2D != null)
		{
			onJointBreak2D.OnNext(brokenJoint);
		}
	}

	public IObservable<Joint2D> OnJointBreak2DAsObservable()
	{
		return onJointBreak2D ?? (onJointBreak2D = new Subject<Joint2D>());
	}

	protected override void RaiseOnCompletedOnDestroy()
	{
		if (onJointBreak != null)
		{
			onJointBreak.OnCompleted();
		}
		if (onJointBreak2D != null)
		{
			onJointBreak2D.OnCompleted();
		}
	}

	public ObservableJointTrigger()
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
