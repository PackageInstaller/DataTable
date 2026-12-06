using UnityEngine;
using UnityEngine.Events;

namespace Utage;

public class WaitTimer : CustomYieldInstruction
{
	private float duration;

	private float delay;

	private bool unscaled;

	private float initTime;

	private bool isStarted;

	private UnityAction<WaitTimer> onStart;

	private UnityAction<WaitTimer> onUpdate;

	private UnityAction<WaitTimer> onComplete;

	public float Time { get; protected set; }

	public float Time01 { get; protected set; }

	public bool IsPaused { get; set; }

	private float DelayTime => delay;

	private float EndTime => delay + duration;

	public override bool keepWaiting => Waiting();

	public WaitTimer(float duration, UnityAction<WaitTimer> onStart = null, UnityAction<WaitTimer> onUpdate = null, UnityAction<WaitTimer> onComplete = null)
	{
		Init(duration, 0f, unscaled: false, onStart, onUpdate, onComplete);
	}

	public WaitTimer(float duration, float delay, UnityAction<WaitTimer> onStart = null, UnityAction<WaitTimer> onUpdate = null, UnityAction<WaitTimer> onComplete = null)
	{
		Init(duration, delay, unscaled: false, onStart, onUpdate, onComplete);
	}

	public WaitTimer(float duration, bool unscaled, UnityAction<WaitTimer> onStart = null, UnityAction<WaitTimer> onUpdate = null, UnityAction<WaitTimer> onComplete = null)
	{
		Init(duration, 0f, unscaled, onStart, onUpdate, onComplete);
	}

	public WaitTimer(float duration, float delay, bool unscaled, UnityAction<WaitTimer> onStart = null, UnityAction<WaitTimer> onUpdate = null, UnityAction<WaitTimer> onComplete = null)
	{
		Init(duration, delay, unscaled, onStart, onUpdate, onComplete);
	}

	private void Init(float duration, float delay, bool unscaled, UnityAction<WaitTimer> onStart, UnityAction<WaitTimer> onUpdate, UnityAction<WaitTimer> onComplete)
	{
		this.duration = duration;
		this.delay = delay;
		this.unscaled = unscaled;
		initTime = 0f;
		this.onStart = onStart;
		this.onUpdate = onUpdate;
		this.onComplete = onComplete;
	}

	private bool Waiting()
	{
		float deltaTime = TimeUtil.GetDeltaTime(unscaled);
		if (DelayTime > initTime)
		{
			if (!IsPaused)
			{
				initTime += deltaTime;
			}
			return true;
		}
		initTime += deltaTime;
		Time = initTime - DelayTime;
		if (duration == 0f)
		{
			Time01 = 1f;
		}
		else
		{
			Time01 = Mathf.Clamp01(Time / duration);
		}
		if (!isStarted)
		{
			if (onStart != null)
			{
				onStart(this);
			}
			isStarted = true;
		}
		if (onUpdate != null)
		{
			onUpdate(this);
		}
		if (initTime >= EndTime)
		{
			if (onComplete != null)
			{
				onComplete(this);
			}
			return false;
		}
		return true;
	}
}
