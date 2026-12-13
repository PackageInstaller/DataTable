using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Tick;

public class TickManager : Singleton<TickManager>
{
	private Dictionary<int, List<Action<float>>> m_globalTickListMap = new Dictionary<int, List<Action<float>>>();

	private Dictionary<int, TickProcess> m_tickProcessMap = new Dictionary<int, TickProcess>();

	private List<int> m_globalIdList = new List<int>();

	private List<Action<float>> m_tempFloatActionList = new List<Action<float>>();

	public void RegisterGlobalTick(Action<float> _1)
	{
		RegisterGlobalTick(0, _1);
	}

	public void UnregisterGlobalTick(Action<float> _1)
	{
		UnregisterGlobalTick(0, _1);
	}

	public void RegisterGlobalTick(int _1, Action<float> _1)
	{
		if (!m_globalTickListMap.TryGetValue(_1, out var value))
		{
			value = new List<Action<float>>();
			m_globalTickListMap.Add(_1, value);
			m_globalIdList.Add(_1);
			m_globalIdList.Sort();
		}
		if (!value.Contains(_1))
		{
			value.Add(_1);
		}
	}

	public void UnregisterGlobalTick(int _1, Action<float> _1)
	{
		if (m_globalTickListMap.TryGetValue(_1, out var value))
		{
			value.Remove(_1);
		}
	}

	public void CreateTickProcess(int _1, float _1)
	{
		TickProcess tickProcess = GetTickProcess(_1);
		if (tickProcess != null)
		{
			Debug.LogError("Error: Trying Create TickProcess has same Id");
		}
		tickProcess = new TickProcess(_1);
		m_tickProcessMap.Add(_1, tickProcess);
	}

	public void RegisterTickProcess(int _1, Action<TickProcess> _1)
	{
		TickProcess tickProcess = GetTickProcess(_1);
		if (tickProcess != null)
		{
			tickProcess.RegisterListener(_1);
		}
		else
		{
			Debug.LogError("Error: Cannot Find TickProcess By Id");
		}
	}

	public void UnregisterTickProcess(int _1, Action<TickProcess> _1)
	{
		GetTickProcess(_1)?.UnregisterListener(_1);
	}

	public void StartTickProcess(int _1)
	{
		GetTickProcess(_1)?.Start();
	}

	public void StopTickProcess(int _1)
	{
		GetTickProcess(_1)?.Stop();
	}

	public void Tick(float _1)
	{
		TickGlobal(_1, _1: false);
		Dictionary<int, TickProcess>.Enumerator enumerator = m_tickProcessMap.GetEnumerator();
		while (enumerator.MoveNext())
		{
			enumerator.Current.Value.Tick(_1);
		}
		enumerator.Dispose();
		TickGlobal(_1, _1: true);
	}

	private void TickGlobal(float _1, bool _1)
	{
		for (int i = 0; i < m_globalIdList.Count; i++)
		{
			int num = m_globalIdList.get_Item(i);
			if (_1 == num > 0 && m_globalTickListMap.TryGetValue(num, out var value))
			{
				m_tempFloatActionList.AddRange(value);
				for (int j = 0; j < m_tempFloatActionList.Count; j++)
				{
					m_tempFloatActionList.get_Item(j)?.Invoke(_1);
				}
				m_tempFloatActionList.Clear();
			}
		}
	}

	private TickProcess GetTickProcess(int _1)
	{
		m_tickProcessMap.TryGetValue(_1, out var value);
		return value;
	}

	private TickProcess GetTickProcess(Action<TickProcess> _1)
	{
		Dictionary<int, TickProcess>.Enumerator enumerator = m_tickProcessMap.GetEnumerator();
		while (enumerator.MoveNext())
		{
			TickProcess value = enumerator.Current.Value;
			if (value.ContainsAction(_1))
			{
				return value;
			}
		}
		enumerator.Dispose();
		return null;
	}
}
