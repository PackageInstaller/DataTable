using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Lens.Framework;
using Unity.Collections;

namespace Azur.Gameplay.PlayTimer;

public class PlayTimerManager : BasePlay
{
	private int m_instanceID;

	private Dictionary<int, BasePlayTimer> m_timerMap;

	private List<BasePlayTimer> m_timerList;

	private List<BasePlayTimer> m_removeTimerList;

	private Dictionary<EPlayTimerType, Type> m_timerTypes;

	private int m_tickTimerId = -1;

	protected override void OnCreate()
	{
		m_timerMap = new Dictionary<int, BasePlayTimer>();
		m_timerList = new List<BasePlayTimer>();
		m_removeTimerList = new List<BasePlayTimer>();
		m_timerTypes = new Dictionary<EPlayTimerType, Type>
		{
			[EPlayTimerType.Dungeon] = typeof(DungeonPlayTimer),
			[EPlayTimerType.Rogue] = typeof(DungeonPlayTimer),
			[EPlayTimerType.Abyss] = typeof(DungeonPlayTimer),
			[EPlayTimerType.CulTrial] = typeof(DungeonPlayTimer),
			[EPlayTimerType.MultipleDungeonSettle] = typeof(MultipleDungeonSettlePlayTimer)
		};
		m_instanceID = 1000;
	}

	protected override void OnDispose()
	{
		if (m_tickTimerId > 0)
		{
			TimerMgr.instance.Stop(m_tickTimerId);
			m_tickTimerId = -1;
		}
		m_timerMap.Clear();
		int count = m_timerList.Count;
		for (int i = 0; i < count; i++)
		{
			ClassManager.Free(m_timerList.get_Item(i));
		}
		m_timerList.Clear();
		m_removeTimerList.Clear();
	}

	public BasePlayTimer GetTimer(int timerID)
	{
		m_timerMap.TryGetValue(timerID, out var value);
		return value;
	}

	public BasePlayTimer GetTimer(EPlayTimerType playType)
	{
		return GetTimer((int)playType);
	}

	public BasePlayTimer GetPreDefineTimer()
	{
		foreach (KeyValuePair<int, BasePlayTimer> item in m_timerMap)
		{
			if (item.Value.ID < 1000)
			{
				return item.Value;
			}
		}
		return null;
	}

	public BasePlayTimer CreateTimer(EPlayTimerType playType, PlayTimerData data, VarList initArgs = null)
	{
		EnsureTickRunning();
		if (!m_timerTypes.TryGetValue(playType, out var value))
		{
			value = typeof(BasePlayTimer);
		}
		if (!m_timerMap.TryGetValue((int)playType, out var value2))
		{
			value2 = ClassManager.Get(value) as BasePlayTimer;
			m_timerList.Add(value2);
		}
		value2.Init((int)playType, data, initArgs);
		m_timerMap.set_Item((int)playType, value2);
		return value2;
	}

	public BasePlayTimer CreateTimer<T>(PlayTimerData data, VarList initArgs = null) where T : BasePlayTimer
	{
		int num = 0;
		do
		{
			m_instanceID++;
			if (m_instanceID < 0)
			{
				m_instanceID = 1000;
			}
		}
		while (m_timerMap.ContainsKey(m_instanceID) && num++ < 10000);
		if (m_timerMap.ContainsKey(m_instanceID))
		{
			MJLog.LogError("CreateTimer: instanceID {0} already exists", m_instanceID);
			return null;
		}
		BasePlayTimer basePlayTimer = ClassManager.Get<T>();
		basePlayTimer.Init(m_instanceID, data, initArgs);
		m_timerMap.set_Item(m_instanceID, basePlayTimer);
		m_timerList.Add(basePlayTimer);
		EnsureTickRunning();
		return basePlayTimer;
	}

	public void FreeTimer(int timerID)
	{
		if (m_timerMap.Remove(timerID, out var value))
		{
			m_removeTimerList.Add(value);
		}
	}

	public void FreeTimer(EPlayTimerType playType)
	{
		FreeTimer((int)playType);
	}

	public void FreeTimer(BasePlayTimer timer)
	{
		FreeTimer(timer.ID);
	}

	private void EnsureTickRunning()
	{
		if (m_tickTimerId <= 0)
		{
			m_tickTimerId = TimerMgr.instance.Repeat(OnTick, 0f, -1, "PlayTimerManager.Tick");
		}
	}

	private void OnTick(float deltaTime)
	{
		RemoveTimers();
		TickTimers(deltaTime);
		if (m_timerList.Count < 1)
		{
			TimerMgr.instance.Stop(m_tickTimerId);
			m_tickTimerId = -1;
		}
	}

	private void RemoveTimers()
	{
		if (m_removeTimerList.Count < 1)
		{
			return;
		}
		foreach (BasePlayTimer removeTimer in m_removeTimerList)
		{
			m_timerList.RemoveSwapBack(removeTimer);
			ClassManager.Free(removeTimer);
		}
		m_removeTimerList.Clear();
	}

	private void TickTimers(float deltaTime)
	{
		int count = m_timerList.Count;
		if (count >= 1)
		{
			for (int i = 0; i < count; i++)
			{
				m_timerList.get_Item(i).Update(deltaTime);
			}
		}
	}

	public void PrintAllComps()
	{
		foreach (KeyValuePair<int, BasePlayTimer> item in m_timerMap)
		{
			_ = item;
		}
	}
}
