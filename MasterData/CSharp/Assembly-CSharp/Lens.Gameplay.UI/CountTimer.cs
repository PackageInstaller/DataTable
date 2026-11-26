using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Lens.Framework;

namespace Lens.Gameplay.UI;

public class CountTimer
{
	private class TimeInfo : IClass
	{
		public string TimerName;

		public int CurrentInterval;

		public int CurrentTotalCount;

		public Action<float> Callback;

		public Action OnComplete;

		public int TotalCount;

		public int Interval;

		public int Negative;

		public HashSet<Action<float>> m_PauseCallbacks;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void OnReset()
		{
			CurrentInterval = 0;
			CurrentTotalCount = 0;
			TotalCount = 0;
			Interval = 0;
		}
	}

	private int m_MultiTeamTimerId;

	private Dictionary<string, HashSet<Action<float>>> m_TimerEvents = new Dictionary<string, HashSet<Action<float>>>();

	private Dictionary<string, bool> m_TempImmediateExecute = new Dictionary<string, bool>();

	private Dictionary<string, TimeInfo> m_CurrentCountMaps = new Dictionary<string, TimeInfo>();

	private Dictionary<string, TimeInfo> m_DealyAddTimeMaps = new Dictionary<string, TimeInfo>();

	private List<string> m_RemoveTimerList = new List<string>();

	private List<string> m_SelfRemoveTimerList = new List<string>();

	private bool m_needRemove;

	public void StartTimer(string timerName, int interval, Action<float> callback, Action onComplete = null, int repeatCount = 0, int startCount = 0, bool isIncrement = true, bool immediateExecute = false)
	{
		if (m_CurrentCountMaps.ContainsKey(timerName) && m_RemoveTimerList.Contains(timerName) && !m_DealyAddTimeMaps.ContainsKey(timerName))
		{
			TimeInfo value = InitTimer(timerName, interval, callback, onComplete, startCount, isIncrement, repeatCount);
			m_DealyAddTimeMaps.Add(timerName, value);
		}
		if (m_CurrentCountMaps.ContainsKey(timerName))
		{
			return;
		}
		TimeInfo timeInfo = InitTimer(timerName, interval, callback, onComplete, startCount, isIncrement, repeatCount);
		m_CurrentCountMaps.TryAdd(timerName, timeInfo);
		m_TempImmediateExecute.TryGetValue(timerName, out var value2);
		m_TempImmediateExecute.Remove(timerName);
		if (immediateExecute | value2)
		{
			timeInfo.Callback?.Invoke(timeInfo.CurrentTotalCount);
		}
		if (timerName == MultiTeamConst.C_READY && m_CurrentCountMaps.ContainsKey(MultiTeamConst.C_READY) && m_TimerEvents.TryGetValue(MultiTeamConst.C_READY, out var value3))
		{
			foreach (Action<float> item in value3)
			{
				item?.Invoke(m_CurrentCountMaps.get_Item(MultiTeamConst.C_READY).CurrentTotalCount);
			}
		}
		if (m_CurrentCountMaps.Count == 1)
		{
			TimerMgr.instance.Stop(m_MultiTeamTimerId);
			m_MultiTeamTimerId = TimerMgr.instance.Repeat(OnCallback, 1f);
		}
		VarList varList = VarList.Get();
		varList.AddString(timerName);
		varList.AddBool(value: true);
		EventAdapter<EMultiTeamEvents>.instance.Dispatch(EMultiTeamEvents.MultiTimer, varList);
	}

	public void ClearTimer(string timerName, bool immediateExecute = false)
	{
		StopTimer(timerName, immediateExecute);
		if (m_SelfRemoveTimerList.Contains(timerName))
		{
			m_SelfRemoveTimerList.Remove(timerName);
		}
	}

	public void AddSelfRemoveTimer(string timerName)
	{
		if (!m_SelfRemoveTimerList.Contains(timerName))
		{
			m_SelfRemoveTimerList.Add(timerName);
		}
	}

	private void StopTimer(string timerName, bool executeCallback = false)
	{
		if (m_CurrentCountMaps.TryGetValue(timerName, out var value))
		{
			if (executeCallback)
			{
				value.OnComplete?.Invoke();
			}
			m_RemoveTimerList.Add(timerName);
			if (m_CurrentCountMaps.Count == 0)
			{
				m_needRemove = true;
				TimerMgr.instance.Stop(m_MultiTeamTimerId);
				m_MultiTeamTimerId = 0;
			}
			VarList varList = VarList.Get();
			varList.AddString(timerName);
			varList.AddBool(value: false);
			EventAdapter<EMultiTeamEvents>.instance.Dispatch(EMultiTeamEvents.MultiTimer, varList);
		}
	}

	public bool IsTimerRunning(string timerName)
	{
		return m_CurrentCountMaps.ContainsKey(timerName);
	}

	public bool InIsRemoveTimer(string timerName)
	{
		return m_RemoveTimerList.Contains(timerName);
	}

	public bool TryGetCurrentTime(string timerName, out float time)
	{
		time = 0f;
		bool flag = m_CurrentCountMaps.TryGetValue(timerName, out var value);
		if (flag)
		{
			time = value.CurrentTotalCount;
		}
		return flag;
	}

	public void StartExistTimer(string timerName, Action<float> callback, Action onComplete = null, bool immediateExecute = false)
	{
		if (m_CurrentCountMaps.TryGetValue(timerName, out var value))
		{
			value.Callback = callback;
			value.OnComplete = onComplete;
			if (immediateExecute)
			{
				value.Callback?.Invoke(value.CurrentTotalCount);
			}
		}
	}

	public void AddExistTimerCallback(string timerName, Action<float> callback, Action onComplete = null, bool immediateExecute = false)
	{
		if (m_CurrentCountMaps.TryGetValue(timerName, out var value))
		{
			TimeInfo timeInfo = value;
			timeInfo.Callback = (Action<float>)Delegate.Combine(timeInfo.Callback, callback);
			TimeInfo timeInfo2 = value;
			timeInfo2.OnComplete = (Action)Delegate.Combine(timeInfo2.OnComplete, onComplete);
			if (immediateExecute)
			{
				value.Callback?.Invoke(value.CurrentTotalCount);
			}
		}
	}

	public void ChangeCurrentTimer(string timerName, int time)
	{
		if (m_CurrentCountMaps.TryGetValue(timerName, out var value))
		{
			value.CurrentTotalCount = time;
		}
	}

	public void RemoveCallback(string timerName)
	{
		if (m_CurrentCountMaps.TryGetValue(timerName, out var value))
		{
			value.Callback = null;
			value.OnComplete = null;
		}
	}

	public void RemoveCallback(string timerName, Action<float> callback = null, Action OnComplete = null)
	{
		if (m_CurrentCountMaps.TryGetValue(timerName, out var value))
		{
			if (callback != null)
			{
				TimeInfo timeInfo = value;
				timeInfo.Callback = (Action<float>)Delegate.Remove(timeInfo.Callback, callback);
			}
			if (OnComplete != null)
			{
				TimeInfo timeInfo2 = value;
				timeInfo2.OnComplete = (Action)Delegate.Remove(timeInfo2.OnComplete, OnComplete);
			}
		}
	}

	public void StopAllTimers()
	{
		foreach (KeyValuePair<string, TimeInfo> currentCountMap in m_CurrentCountMaps)
		{
			if (!m_SelfRemoveTimerList.Contains(currentCountMap.Key))
			{
				StopTimer(currentCountMap.Key);
			}
		}
		foreach (string removeTimer in m_RemoveTimerList)
		{
			if (m_CurrentCountMaps.Remove(removeTimer, out var value))
			{
				ClassManager.Free(value);
			}
		}
		m_RemoveTimerList.Clear();
	}

	public void AddEventTimer(string timerName, Action<float> callback, bool immediateExecute = false)
	{
		m_TempImmediateExecute.TryAdd(timerName, immediateExecute);
		if (m_TimerEvents.TryGetValue(timerName, out var value))
		{
			if (!value.Contains(callback))
			{
				value.Add(callback);
			}
		}
		else
		{
			HashSet<Action<float>> hashSet = new HashSet<Action<float>>();
			hashSet.Add(callback);
			m_TimerEvents.Add(timerName, hashSet);
		}
	}

	public void PauseCallback(string timerName, bool pause, Action<float> callback)
	{
		if (callback == null || !m_CurrentCountMaps.TryGetValue(timerName, out var value))
		{
			return;
		}
		if (pause)
		{
			if (!value.m_PauseCallbacks.Contains(callback))
			{
				value.m_PauseCallbacks.Add(callback);
			}
		}
		else if (value.m_PauseCallbacks.Contains(callback))
		{
			value.m_PauseCallbacks.Remove(callback);
		}
	}

	public void RemoveEventTimer(string timerName, Action<float> callback)
	{
		if (m_TimerEvents.TryGetValue(timerName, out var value))
		{
			value.Remove(callback);
		}
	}

	private void OnCallback(float deltaTime)
	{
		if (m_CurrentCountMaps.Count == 0 && m_RemoveTimerList.Count > 0)
		{
			return;
		}
		foreach (KeyValuePair<string, TimeInfo> currentCountMap in m_CurrentCountMaps)
		{
			int num = (int)deltaTime;
			currentCountMap.Value.CurrentInterval -= num;
			currentCountMap.Value.CurrentTotalCount += currentCountMap.Value.Negative * num;
			if (currentCountMap.Value.CurrentInterval <= 0)
			{
				currentCountMap.Value.Callback?.Invoke(currentCountMap.Value.CurrentTotalCount);
				currentCountMap.Value.CurrentInterval = currentCountMap.Value.Interval;
				if (m_TimerEvents.TryGetValue(currentCountMap.Key, out var value))
				{
					foreach (Action<float> item in value)
					{
						if (!currentCountMap.Value.m_PauseCallbacks.Contains(item) && m_RemoveTimerList.Count == 0)
						{
							item?.Invoke(currentCountMap.Value.CurrentTotalCount);
						}
					}
				}
			}
			if (currentCountMap.Value.Negative < 0 && currentCountMap.Value.CurrentTotalCount <= currentCountMap.Value.TotalCount)
			{
				StopTimer(currentCountMap.Key, executeCallback: true);
			}
			if (currentCountMap.Value.Negative > 0 && currentCountMap.Value.CurrentTotalCount >= currentCountMap.Value.TotalCount)
			{
				StopTimer(currentCountMap.Key, executeCallback: true);
			}
		}
		foreach (string removeTimer in m_RemoveTimerList)
		{
			if (m_CurrentCountMaps.Remove(removeTimer, out var value2))
			{
				ClassManager.Free(value2);
			}
		}
		m_RemoveTimerList.Clear();
		foreach (KeyValuePair<string, TimeInfo> dealyAddTimeMap in m_DealyAddTimeMaps)
		{
			if (!m_RemoveTimerList.Contains(dealyAddTimeMap.Key))
			{
				TimeInfo value3 = dealyAddTimeMap.Value;
				m_CurrentCountMaps.TryAdd(dealyAddTimeMap.Key, value3);
			}
		}
		m_DealyAddTimeMaps.Clear();
	}

	private TimeInfo InitTimer(string timerName, int interval, Action<float> callback, Action onComplete, int startCount, bool isIncrement, int repeatCount)
	{
		TimeInfo timeInfo = ClassManager.Get<TimeInfo>();
		timeInfo.TimerName = timerName;
		timeInfo.Callback = callback;
		timeInfo.OnComplete = onComplete;
		timeInfo.m_PauseCallbacks = new HashSet<Action<float>>();
		int num = ((repeatCount <= 0) ? int.MaxValue : (repeatCount * interval));
		timeInfo.TotalCount = (isIncrement ? (startCount + num) : (startCount - num));
		timeInfo.Interval = interval;
		timeInfo.Negative = (isIncrement ? 1 : (-1));
		timeInfo.CurrentInterval = interval;
		timeInfo.CurrentTotalCount = ((startCount == -1) ? timeInfo.TotalCount : startCount);
		return timeInfo;
	}
}
