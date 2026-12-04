#define LOG_PUBLISH
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using CSnap.Core;
using UnityEngine;

namespace CSnap.Client;

public class TimerManager : MonoSingleton<TimerManager>
{
	public delegate void TimerHandler();

	private uint nextTimerId = 1u;

	private Dictionary<uint, ITimerData> _timerDatas = new Dictionary<uint, ITimerData>();

	private List<ITimerData> _addTimerDatas = new List<ITimerData>();

	private List<ITimerData> _removeTimerDatas = new List<ITimerData>();

	private bool startTimeListen;

	private float _timeCross;

	[Conditional("Timer_Debug")]
	private void Debug(string str)
	{
	}

	public void SetTimeListenStart()
	{
		startTimeListen = true;
	}

	private void FixedUpdate()
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		foreach (ITimerData addTimerData in _addTimerDatas)
		{
			_timerDatas.Add(addTimerData.timerId, addTimerData);
		}
		_addTimerDatas.Clear();
		foreach (ITimerData value in _timerDatas.Values)
		{
			if (value.isRemoved)
			{
				_removeTimerDatas.Add(value);
			}
			else if (realtimeSinceStartup > value.nextTriggerTime)
			{
				switch (value.type)
				{
				case ETimerType.Normal:
					UpdataTimer_Normal(value as TimerData, realtimeSinceStartup);
					break;
				case ETimerType.Coroutine:
					UpdataTimer_Coroutine(value as CoTimerData, realtimeSinceStartup);
					break;
				}
			}
		}
		foreach (ITimerData removeTimerData in _removeTimerDatas)
		{
			_ = _timerDatas.get_Item(removeTimerData.timerId) is CoTimerData;
			_timerDatas.Remove(removeTimerData.timerId);
		}
		_removeTimerDatas.Clear();
		if (startTimeListen)
		{
			_timeCross += realtimeSinceStartup;
			if (_timeCross > 1f)
			{
				_timeCross--;
				CheckCurrentDayKeyTime();
			}
		}
	}

	private void CheckCurrentDayKeyTime()
	{
		if (Util.GetServerTimeStamp() == Util.GetCurrentDayKeyTimestamp(0, 0, 0, -1L))
		{
			Signals.Get<TimeDay0Signal>().Dispatch();
		}
		else if (Util.GetServerTimeStamp() == Util.GetCurrentDayKeyTimestamp(4, 0, 0, -1L))
		{
			Signals.Get<TimeDay4Signal>().Dispatch();
		}
		else if (Util.GetServerTimeStamp() == Util.GetCurrentDayKeyTimestamp(12, 0, 0, -1L))
		{
			Signals.Get<TimeDay12Signal>().Dispatch();
		}
	}

	protected override void Dispose()
	{
		nextTimerId = 1u;
		_timerDatas.Clear();
		_removeTimerDatas.Clear();
	}

	private void UpdataTimer_Normal(TimerData timerData, float curTime)
	{
		try
		{
			timerData.callback();
		}
		catch (Exception ex)
		{
			Log.Error($"[TimerManager] 回调异常: {ex}--{ex.Message}");
			timerData.isRemoved = true;
		}
		if (timerData.repeat != -1)
		{
			timerData.repeat--;
		}
		if (timerData.repeat == 0)
		{
			timerData.isRemoved = true;
			_removeTimerDatas.Add(timerData);
		}
		else
		{
			timerData.nextTriggerTime = curTime + timerData.intervalTime;
		}
	}

	private void UpdataTimer_Coroutine(CoTimerData timerData, float curTime)
	{
		if (timerData.routine.MoveNext())
		{
			timerData.nextTriggerTime = curTime + timerData.intervalTime;
		}
		else
		{
			timerData.isRemoved = true;
		}
	}

	private uint GetNewTimerId()
	{
		if (!_timerDatas.ContainsKey(++nextTimerId))
		{
			return nextTimerId;
		}
		for (uint num = 0u; num < 10000; num++)
		{
			if (!_timerDatas.ContainsKey(++nextTimerId))
			{
				return nextTimerId;
			}
		}
		return 0u;
	}

	public uint AddTimer(TimerHandler callback, float delayTime, int repeat = 1, float intervalTime = 0f)
	{
		TimerData timerData = new TimerData();
		timerData.timerId = GetNewTimerId();
		timerData.callback = callback;
		timerData.intervalTime = intervalTime;
		timerData.repeat = repeat;
		timerData.nextTriggerTime = Time.realtimeSinceStartup + delayTime;
		_addTimerDatas.Add(timerData);
		return timerData.timerId;
	}

	public uint AddTimer(TimerHandler callback, Animation ani, string aniName)
	{
		if (ani.GetClip(aniName) != null)
		{
			return AddTimer(callback, ani.get_Item(aniName).clip);
		}
		return 0u;
	}

	public uint AddTimer(TimerHandler callback, AnimationClip clip)
	{
		TimerData timerData = new TimerData();
		timerData.timerId = GetNewTimerId();
		timerData.callback = callback;
		timerData.intervalTime = 0f;
		timerData.repeat = 1;
		timerData.nextTriggerTime = Time.realtimeSinceStartup + clip.length;
		_addTimerDatas.Add(timerData);
		return timerData.timerId;
	}

	public uint AddTimer(IEnumerator routine, float intervalTime = 0f)
	{
		CoTimerData coTimerData = new CoTimerData();
		coTimerData.timerId = GetNewTimerId();
		coTimerData.routine = routine;
		coTimerData.intervalTime = intervalTime;
		coTimerData.nextTriggerTime = Time.realtimeSinceStartup;
		_addTimerDatas.Add(coTimerData);
		return coTimerData.timerId;
	}

	public void RemoveTimer(uint timerId)
	{
		if (_timerDatas.ContainsKey(timerId))
		{
			_timerDatas.get_Item(timerId).isRemoved = true;
			return;
		}
		for (int i = 0; i < _addTimerDatas.Count; i++)
		{
			if (_addTimerDatas.get_Item(i).timerId == timerId)
			{
				_addTimerDatas.get_Item(i).isRemoved = true;
				break;
			}
		}
	}

	public void RemoveAllTimer()
	{
		_timerDatas.Clear();
	}

	public bool CheckTimerValid(uint timerId)
	{
		if (_timerDatas.ContainsKey(timerId))
		{
			return !_timerDatas.get_Item(timerId).isRemoved;
		}
		return false;
	}
}
