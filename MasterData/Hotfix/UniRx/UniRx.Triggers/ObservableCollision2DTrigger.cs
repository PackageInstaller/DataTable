using System;
using UnityEngine;

namespace UniRx.Triggers;

[DisallowMultipleComponent]
public class ObservableCollision2DTrigger : ObservableTriggerBase
{
	private Subject<Collision2D> onCollisionEnter2D;

	private Subject<Collision2D> onCollisionExit2D;

	private Subject<Collision2D> onCollisionStay2D;

	private void OnCollisionEnter2D(Collision2D coll)
	{
		if (onCollisionEnter2D != null)
		{
			onCollisionEnter2D.OnNext(coll);
		}
	}

	public IObservable<Collision2D> OnCollisionEnter2DAsObservable()
	{
		return onCollisionEnter2D ?? (onCollisionEnter2D = new Subject<Collision2D>());
	}

	private void OnCollisionExit2D(Collision2D coll)
	{
		if (onCollisionExit2D != null)
		{
			onCollisionExit2D.OnNext(coll);
		}
	}

	public IObservable<Collision2D> OnCollisionExit2DAsObservable()
	{
		return onCollisionExit2D ?? (onCollisionExit2D = new Subject<Collision2D>());
	}

	private void OnCollisionStay2D(Collision2D coll)
	{
		if (onCollisionStay2D != null)
		{
			onCollisionStay2D.OnNext(coll);
		}
	}

	public IObservable<Collision2D> OnCollisionStay2DAsObservable()
	{
		return onCollisionStay2D ?? (onCollisionStay2D = new Subject<Collision2D>());
	}

	protected override void RaiseOnCompletedOnDestroy()
	{
		if (onCollisionEnter2D != null)
		{
			onCollisionEnter2D.OnCompleted();
		}
		if (onCollisionExit2D != null)
		{
			onCollisionExit2D.OnCompleted();
		}
		if (onCollisionStay2D != null)
		{
			onCollisionStay2D.OnCompleted();
		}
	}

	public ObservableCollision2DTrigger()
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
