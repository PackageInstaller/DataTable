using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WMTimer
{
	private class WMTimerManager : HotBehaviour
	{
		private List<WMTimer> _timers = new List<WMTimer>();

		private List<WMTimer> _timersToAdd = new List<WMTimer>();

		public void RegisterTimer(WMTimer timer)
		{
			_timersToAdd.Add(timer);
		}

		public override void Update()
		{
			if (_timersToAdd.Count > 0)
			{
				_timers.AddRange(_timersToAdd);
				_timersToAdd.Clear();
			}
			for (int i = 0; i < _timers.Count; i++)
			{
				_timers.get_Item(i).UpdateTime();
			}
			_timers.RemoveAll((WMTimer t) => t.isDone);
		}

		public void StartWaitForSeveralFrame(int frameCount, CallBackVoid countDownCb)
		{
			StartCoroutine(WaitForSeveralFrame(frameCount, countDownCb));
		}

		private IEnumerator WaitForSeveralFrame(int frameCount, CallBackVoid countDownCb)
		{
			while (frameCount > 0)
			{
				yield return new WaitForEndOfFrame();
				frameCount--;
			}
			countDownCb?.Invoke();
		}

		public void Destroy()
		{
			_timers.Clear();
			_timersToAdd.Clear();
			HotBehaviour.Destroy(gameObject);
		}
	}

	private bool _isCompleted;

	private bool _isCancelled;

	private bool hasCancelValue;

	private float _timeElapsedBeforeCancel;

	private readonly HotBehaviour _autoDestroyOwner;

	private readonly bool _hasAutoDestroyOwner;

	private readonly Action<IParam> _onComplete;

	private readonly IParam _iParam;

	private readonly float _duration;

	private readonly bool _isLooped;

	private readonly bool usesRealTime;

	private float _startTime;

	private static WMTimerManager _manager;

	private bool isDone => _isCompleted || _isCancelled || isOwnerDestroyed;

	private bool isOwnerDestroyed => _hasAutoDestroyOwner && _autoDestroyOwner == null;

	private WMTimer(float duration, bool isLooped, bool usesRealTime, Action<IParam> onComplete, IParam iParam, HotBehaviour autoDestroyOwner)
	{
		_duration = duration;
		_isLooped = isLooped;
		this.usesRealTime = usesRealTime;
		_onComplete = onComplete;
		_iParam = iParam;
		_autoDestroyOwner = autoDestroyOwner;
		_hasAutoDestroyOwner = autoDestroyOwner != null;
		_startTime = GetWorldTime();
	}

	public static WMTimer Delay(float delay, Action onComplete, bool useRealTime = false, HotBehaviour autoDestroyOwner = null)
	{
		return Register(delay, (IParam iParam) =>
		{
			onComplete();
		}, null, isLooped: false, useRealTime, autoDestroyOwner);
	}

	public static WMTimer Delay(float delay, IParam iParam, Action<IParam> onComplete, bool useRealTime = false, HotBehaviour autoDestroyOwner = null)
	{
		return Register(delay, onComplete, iParam, isLooped: false, useRealTime, autoDestroyOwner);
	}

	public static WMTimer Loop(float interval, IParam iParam, Action<IParam> onComplete, bool useRealTime = false, HotBehaviour autoDestroyOwner = null)
	{
		return Register(interval, onComplete, iParam, isLooped: true, useRealTime, autoDestroyOwner);
	}

	public static WMTimer Create(float duration, Action<IParam> onComplete, IParam iParam, bool isLooped, bool useRealTime = false, HotBehaviour autoDestroyOwner = null)
	{
		return Register(duration, onComplete, iParam, isLooped, useRealTime, autoDestroyOwner);
	}

	public static void WaitForSeveralFrame(int frameCount, CallBackVoid countDownCb)
	{
		if (_manager == null)
		{
			InitManager();
		}
		if ((object)_manager != null)
		{
			_manager.StartWaitForSeveralFrame(frameCount, countDownCb);
		}
	}

	private static void InitManager()
	{
		GameObject gameObject = new GameObject();
		gameObject.name = "WMTimerManager";
		GameObject gameObject2 = gameObject;
		UnityEngine.Object.DontDestroyOnLoad(gameObject2);
		_manager = gameObject2.AddHotComponent<WMTimerManager>();
	}

	public static void DestroyManager()
	{
		if (!(_manager == null))
		{
			_manager.Destroy();
			_manager = null;
		}
	}

	public static void Cancel(WMTimer timer)
	{
		timer?.Cancel();
	}

	private static WMTimer Register(float duration, Action<IParam> onComplete, IParam iParam, bool isLooped = false, bool useRealTime = false, HotBehaviour autoDestroyOwner = null)
	{
		if (_manager == null)
		{
			InitManager();
		}
		WMTimer wMTimer = new WMTimer(duration, isLooped, useRealTime, onComplete, iParam, autoDestroyOwner);
		_manager.RegisterTimer(wMTimer);
		return wMTimer;
	}

	private float GetWorldTime()
	{
		return (!usesRealTime) ? Time.time : Time.realtimeSinceStartup;
	}

	private float GetFireTime()
	{
		return _startTime + _duration;
	}

	private void UpdateTime()
	{
		if (isDone || !(GetWorldTime() >= GetFireTime()))
		{
			return;
		}
		try
		{
			if (_onComplete != null)
			{
				_onComplete(_iParam);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.ToString());
		}
		if (_isLooped)
		{
			_startTime = GetWorldTime();
		}
		else
		{
			_isCompleted = true;
		}
	}

	private void Cancel()
	{
		if (!isDone)
		{
			_isCancelled = true;
			_timeElapsedBeforeCancel = GetTimeElapsed();
			hasCancelValue = true;
		}
	}

	private float GetTimeElapsed()
	{
		if (_isCompleted || GetWorldTime() >= GetFireTime())
		{
			return _duration;
		}
		return (!hasCancelValue) ? (GetWorldTime() - _startTime) : _timeElapsedBeforeCancel;
	}
}
