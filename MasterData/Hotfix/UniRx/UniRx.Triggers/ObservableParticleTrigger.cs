using System;
using UnityEngine;

namespace UniRx.Triggers;

[DisallowMultipleComponent]
public class ObservableParticleTrigger : ObservableTriggerBase
{
	private Subject<GameObject> onParticleCollision;

	private Subject<Unit> onParticleTrigger;

	private void OnParticleCollision(GameObject other)
	{
		if (onParticleCollision != null)
		{
			onParticleCollision.OnNext(other);
		}
	}

	public IObservable<GameObject> OnParticleCollisionAsObservable()
	{
		return onParticleCollision ?? (onParticleCollision = new Subject<GameObject>());
	}

	private void OnParticleTrigger()
	{
		if (onParticleTrigger != null)
		{
			onParticleTrigger.OnNext(Unit.Default);
		}
	}

	public IObservable<Unit> OnParticleTriggerAsObservable()
	{
		return onParticleTrigger ?? (onParticleTrigger = new Subject<Unit>());
	}

	protected override void RaiseOnCompletedOnDestroy()
	{
		if (onParticleCollision != null)
		{
			onParticleCollision.OnCompleted();
		}
		if (onParticleTrigger != null)
		{
			onParticleTrigger.OnCompleted();
		}
	}

	public ObservableParticleTrigger()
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
