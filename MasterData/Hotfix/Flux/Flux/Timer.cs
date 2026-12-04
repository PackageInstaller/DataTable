using System;
using UnityEngine;

namespace Flux;

[Serializable]
public class Timer
{
	private float duration;

	private bool isIgnoreTimeScale = true;

	private bool isAutoDestroy = true;

	private bool isRepeate;

	private float startTime;

	private float pauseTime;

	private float pauseOffsetTime;

	private float timer;

	private float lastTime;

	private EnumTimerState state = EnumTimerState.Timing;

	public EnumTimerState State => state;

	private float Time_
	{
		get
		{
			if (!isIgnoreTimeScale)
			{
				return Time.time;
			}
			return Time.realtimeSinceStartup;
		}
	}

	public float Duration
	{
		get
		{
			return duration;
		}
		private set
		{
			duration = value;
		}
	}

	public bool IsIgnoreTimeScale => isIgnoreTimeScale;

	public bool IsAutoDestroy => isAutoDestroy;

	public float CurrentTime => Time_ - pauseOffsetTime - startTime;

	public float RemainderTime => Duration - CurrentTime;

	public float Progress => Mathf.Clamp(CurrentTime / Duration, 0f, 1f);

	private event TimerCompleteHandler onTimerComplete;

	private event TimerUpdateHandler onTimerUpdate;

	private event TimerCheckInterruptHandler onCheckInterrupt;

	private event TimerInterruptHandler onInterrupt;

	public event Action onDestroy;

	public event Action onPause;

	public event Action onResume;

	public void Update()
	{
		if (state != EnumTimerState.Timing)
		{
			return;
		}
		if (onCheckInterrupt != null && onCheckInterrupt())
		{
			if (onInterrupt != null)
			{
				onInterrupt();
			}
			Pause();
		}
		timer = Time_ - pauseOffsetTime - startTime;
		if (onTimerUpdate != null)
		{
			onTimerUpdate(Mathf.Clamp(timer / Duration, 0f, 1f), timer - lastTime);
		}
		if (timer > Duration)
		{
			if (onTimerComplete != null)
			{
				onTimerComplete();
			}
			if (isRepeate)
			{
				Reset();
			}
			else if (IsAutoDestroy)
			{
				Destroy();
			}
			else
			{
				ResetAndStandBy();
			}
		}
		lastTime = timer;
	}

	public void Pause()
	{
		if (onPause != null)
		{
			onPause();
		}
		if (state == EnumTimerState.Timing)
		{
			state = EnumTimerState.Pause;
			pauseTime = Time_;
		}
	}

	public void Resume()
	{
		if (onResume != null)
		{
			onResume();
		}
		if (state == EnumTimerState.Pause && !MonoSingleton<TimerManager>.Instance.IsGlobalPause)
		{
			state = EnumTimerState.Timing;
			pauseOffsetTime += Time_ - pauseTime;
		}
	}

	public void Reset()
	{
		startTime = Time_;
		pauseOffsetTime = 0f;
		state = EnumTimerState.Timing;
	}

	public void Start()
	{
		state = EnumTimerState.Timing;
	}

	public void ResetAndStandBy()
	{
		Reset();
		state = EnumTimerState.StandBy;
	}

	public void Destroy()
	{
		if (state != EnumTimerState.Destroy)
		{
			onTimerComplete = null;
			onTimerUpdate = null;
			state = EnumTimerState.Destroy;
			if (onDestroy != null)
			{
				onDestroy();
			}
		}
	}

	public Timer(float _duration, TimerCompleteHandler onCompelte = null, TimerUpdateHandler onUpdate = null, bool _isIgnoreTimeScale = true, bool _isRepeate = false, TimerCheckInterruptHandler _onCheckInterrupt = null, TimerInterruptHandler _onInterrupt = null, bool _isAutoDestroy = true)
	{
		Duration = _duration;
		isIgnoreTimeScale = _isIgnoreTimeScale;
		isRepeate = _isRepeate;
		isAutoDestroy = _isAutoDestroy;
		onTimerComplete = onCompelte;
		onTimerUpdate = onUpdate;
		onCheckInterrupt = _onCheckInterrupt;
		onInterrupt = _onInterrupt;
		startTime = Time_;
		pauseTime = 0f;
		pauseOffsetTime = 0f;
		state = EnumTimerState.Timing;
	}

	public void Run()
	{
		MonoSingleton<TimerManager>.Instance.Register(this);
	}
}
