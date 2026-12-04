using UnityEngine;

namespace Flux;

public abstract class FTweenEvent<T> : FEvent where T : FTweenBase
{
	[SerializeField]
	protected T _tween;

	public T Tween => _tween;

	protected override void OnTrigger(float timeSinceTrigger)
	{
		if (EnableEvent)
		{
			OnUpdateEvent(timeSinceTrigger);
		}
	}

	protected override void OnUpdateEvent(float timeSinceTrigger)
	{
		if (EnableEvent)
		{
			float t = timeSinceTrigger / LengthTime;
			ApplyProperty(t);
		}
	}

	protected override void OnFinish()
	{
		if (EnableEvent)
		{
			ApplyProperty(1f);
		}
	}

	protected override void OnStop()
	{
		if (EnableEvent)
		{
			ApplyProperty(0f);
		}
	}

	protected abstract void ApplyProperty(float t);
}
