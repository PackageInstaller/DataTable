using System;
using UnityEngine;

namespace UniRx.Triggers;

[DisallowMultipleComponent]
public class ObservableTriggerTrigger : ObservableTriggerBase
{
	private Subject<Collider> onTriggerEnter;

	private Subject<Collider> onTriggerExit;

	private Subject<Collider> onTriggerStay;

	private void OnTriggerEnter(Collider other)
	{
		if (onTriggerEnter != null)
		{
			onTriggerEnter.OnNext(other);
		}
	}

	public IObservable<Collider> OnTriggerEnterAsObservable()
	{
		return onTriggerEnter ?? (onTriggerEnter = new Subject<Collider>());
	}

	private void OnTriggerExit(Collider other)
	{
		if (onTriggerExit != null)
		{
			onTriggerExit.OnNext(other);
		}
	}

	public IObservable<Collider> OnTriggerExitAsObservable()
	{
		return onTriggerExit ?? (onTriggerExit = new Subject<Collider>());
	}

	private void OnTriggerStay(Collider other)
	{
		if (onTriggerStay != null)
		{
			onTriggerStay.OnNext(other);
		}
	}

	public IObservable<Collider> OnTriggerStayAsObservable()
	{
		return onTriggerStay ?? (onTriggerStay = new Subject<Collider>());
	}

	protected override void RaiseOnCompletedOnDestroy()
	{
		if (onTriggerEnter != null)
		{
			onTriggerEnter.OnCompleted();
		}
		if (onTriggerExit != null)
		{
			onTriggerExit.OnCompleted();
		}
		if (onTriggerStay != null)
		{
			onTriggerStay.OnCompleted();
		}
	}

	public ObservableTriggerTrigger()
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
