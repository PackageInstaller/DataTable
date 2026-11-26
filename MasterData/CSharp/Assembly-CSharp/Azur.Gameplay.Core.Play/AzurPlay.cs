using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using UnityEngine;

namespace Azur.Gameplay.Core.Play;

public class AzurPlay
{
	public static float s_AzurPlayUpdateMaxTime;

	private static Dictionary<Type, BasePlay> m_AzurPlaysDict;

	private List<BasePlay> m_UpdateList;

	private List<BasePlay> m_WorldUpdateList;

	private AzurPlayUpdateDriver m_UpdateDriver;

	private AzurPlayUpdateDriver m_WorldUpdateDriver;

	private Stopwatch _monitor;

	private int _updateIndex;

	private int _worldUpdateIndex;

	public List<BasePlay> AllPlayList { get; private set; }

	public static void SetAzurPlayUpdateLimit(float ms)
	{
		s_AzurPlayUpdateMaxTime = (long)(ms * 10000f);
	}

	public static float GetAzurPlayUpdateLimit()
	{
		return s_AzurPlayUpdateMaxTime * 1f / 10000f;
	}

	public void Init()
	{
		m_AzurPlaysDict = new Dictionary<Type, BasePlay>();
		AllPlayList = new List<BasePlay>();
		m_UpdateList = new List<BasePlay>();
		m_WorldUpdateList = new List<BasePlay>();
		_monitor = new Stopwatch();
		_updateIndex = 0;
		_worldUpdateIndex = 0;
		m_UpdateDriver = new AzurPlayUpdateDriver();
		m_UpdateDriver.Init(useWorldUpdate: false);
		m_WorldUpdateDriver = new AzurPlayUpdateDriver();
		m_WorldUpdateDriver.Init(useWorldUpdate: true);
	}

	public void Dispose()
	{
		DisposeAllPlays();
		AllPlayList.Clear();
		AllPlayList = null;
		m_UpdateList.Clear();
		m_UpdateList = null;
		m_WorldUpdateList.Clear();
		m_WorldUpdateList = null;
		m_AzurPlaysDict.Clear();
		m_AzurPlaysDict = null;
		m_UpdateDriver.Dispose();
		m_UpdateDriver = null;
		m_WorldUpdateDriver.Dispose();
		m_WorldUpdateDriver = null;
		_monitor.Stop();
		_monitor = null;
		_updateIndex = 0;
		_worldUpdateIndex = 0;
	}

	public BasePlay CreatePlayByType(Type type, string describe = null, EPlayPriority priority = EPlayPriority.Common)
	{
		BasePlay basePlay = Activator.CreateInstance(type) as BasePlay;
		basePlay.describe = describe;
		AllPlayList.Add(basePlay);
		m_AzurPlaysDict.Add(type, basePlay);
		Type typeFromHandle = typeof(BasePlay);
		if (type.GetMethod("OnUpdate", BindingFlags.Instance | BindingFlags.NonPublic)?.DeclaringType != typeFromHandle)
		{
			m_UpdateList.Add(basePlay);
			m_UpdateDriver.AddUpdatePlay(priority, basePlay);
		}
		if (type.GetMethod("OnWorldUpdate", BindingFlags.Instance | BindingFlags.NonPublic)?.DeclaringType != typeFromHandle)
		{
			m_WorldUpdateList.Add(basePlay);
			m_WorldUpdateDriver.AddUpdatePlay(priority, basePlay);
		}
		return basePlay;
	}

	public void InitAllPlays()
	{
		for (int i = 0; i < AllPlayList.Count; i++)
		{
			AllPlayList.get_Item(i).Init();
		}
	}

	public void DisposePlay(BasePlay subPlay)
	{
		subPlay.Dispose();
		Type type = subPlay.GetType();
		if (m_AzurPlaysDict.ContainsKey(type))
		{
			AllPlayList.Remove(subPlay);
			m_AzurPlaysDict.Remove(type);
			if (m_UpdateList.Contains(subPlay))
			{
				m_UpdateList.Remove(subPlay);
			}
			if (m_WorldUpdateList.Contains(subPlay))
			{
				m_WorldUpdateList.Remove(subPlay);
			}
			m_UpdateDriver?.RemoveUpdatePlay(subPlay);
			m_WorldUpdateDriver?.RemoveUpdatePlay(subPlay);
		}
	}

	public void DisposeAllPlays()
	{
		for (int num = AllPlayList.Count - 1; num >= 0; num--)
		{
			DisposePlay(AllPlayList.get_Item(num));
		}
		AllPlayList.Clear();
		m_UpdateList.Clear();
		m_WorldUpdateList.Clear();
		m_AzurPlaysDict.Clear();
		m_UpdateDriver?.Clear();
		m_WorldUpdateDriver?.Clear();
	}

	public bool Update(float executableTicks)
	{
		if (executableTicks <= 0f)
		{
			return true;
		}
		if (s_AzurPlayUpdateMaxTime > 0f)
		{
			return UpdateByPriority(executableTicks);
		}
		long num = 0L;
		for (int i = _updateIndex; i < m_UpdateList.Count; i++)
		{
			_monitor.Restart();
			m_UpdateList.get_Item(i).Update();
			_monitor.Stop();
			num += _monitor.ElapsedTicks;
			if ((float)num > executableTicks)
			{
				_updateIndex = i + 1;
				if (_updateIndex >= m_UpdateList.Count)
				{
					_updateIndex = 0;
					return true;
				}
				return false;
			}
		}
		_monitor.Reset();
		_updateIndex = 0;
		return true;
	}

	public void WorldUpdate(float executableTicks)
	{
		if (executableTicks <= 0f)
		{
			return;
		}
		if (s_AzurPlayUpdateMaxTime > 0f)
		{
			WorldUpdateByPriority(executableTicks);
			return;
		}
		long num = 0L;
		for (int i = _worldUpdateIndex; i < m_WorldUpdateList.Count; i++)
		{
			_monitor.Restart();
			m_WorldUpdateList.get_Item(i).WorldUpdate();
			_monitor.Stop();
			num += _monitor.ElapsedTicks;
			if ((float)num > executableTicks)
			{
				_worldUpdateIndex = i + 1;
				if (_worldUpdateIndex >= m_WorldUpdateList.Count)
				{
					_worldUpdateIndex = 0;
				}
				return;
			}
		}
		_monitor.Reset();
		_worldUpdateIndex = 0;
	}

	private bool UpdateByPriority(float executableTicks)
	{
		float executableTicks2 = Mathf.Min(executableTicks, s_AzurPlayUpdateMaxTime);
		bool flag = m_UpdateDriver.Tick(executableTicks2);
		return true;
	}

	private bool WorldUpdateByPriority(float executableTicks)
	{
		float executableTicks2 = Mathf.Min(executableTicks, s_AzurPlayUpdateMaxTime);
		bool flag = m_WorldUpdateDriver.Tick(executableTicks2);
		return true;
	}
}
