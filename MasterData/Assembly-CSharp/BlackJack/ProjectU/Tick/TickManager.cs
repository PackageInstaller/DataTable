using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Tick;

public class TickManager : Singleton<TickManager>
{
	private Dictionary<int, List<Action<float>>> m_globalTickListMap = new Dictionary<int, List<Action<float>>>();

	private Dictionary<int, TickProcess> m_tickProcessMap = new Dictionary<int, TickProcess>();

	private List<int> m_globalIdList = new List<int>();

	private List<Action<float>> m_tempFloatActionList = new List<Action<float>>();

	public void RegisterGlobalTick(Action<float> p1)
	{
		RegisterGlobalTick(0, p1);
	}

	public void UnregisterGlobalTick(Action<float> p1)
	{
		UnregisterGlobalTick(0, p1);
	}

	public void RegisterGlobalTick(int p1, Action<float> p2)
	{
		if (!m_globalTickListMap.TryGetValue(p1, out var value))
		{
			value = new List<Action<float>>();
			m_globalTickListMap.Add(p1, value);
			m_globalIdList.Add(p1);
			m_globalIdList.Sort();
		}
		if (!value.Contains(p2))
		{
			value.Add(p2);
		}
	}

	public void UnregisterGlobalTick(int p1, Action<float> p2)
	{
		if (m_globalTickListMap.TryGetValue(p1, out var value))
		{
			value.Remove(p2);
		}
	}

	public void CreateTickProcess(int p1, float p2)
	{
		TickProcess tickProcess = GetTickProcess(p1);
		if (tickProcess != null)
		{
			Debug.LogError("Error: Trying Create TickProcess has same Id");
		}
		tickProcess = new TickProcess(p2);
		m_tickProcessMap.Add(p1, tickProcess);
	}

	public void RegisterTickProcess(int p1, Action<TickProcess> p2)
	{
		TickProcess tickProcess = GetTickProcess(p1);
		if (tickProcess != null)
		{
			tickProcess.RegisterListener(p2);
		}
		else
		{
			Debug.LogError("Error: Cannot Find TickProcess By Id");
		}
	}

	public void UnregisterTickProcess(int p1, Action<TickProcess> p2)
	{
		GetTickProcess(p1)?.UnregisterListener(p2);
	}

	public void StartTickProcess(int p1)
	{
		GetTickProcess(p1)?.Start();
	}

	public void StopTickProcess(int p1)
	{
		GetTickProcess(p1)?.Stop();
	}

	public void Tick(float p1)
	{
		TickGlobal(p1, p2: false);
		Dictionary<int, TickProcess>.Enumerator enumerator = m_tickProcessMap.GetEnumerator();
		while (enumerator.MoveNext())
		{
			enumerator.Current.Value.Tick(p1);
		}
		enumerator.Dispose();
		TickGlobal(p1, p2: true);
	}

	private void TickGlobal(float p1, bool p2)
	{
		for (int i = 0; i < m_globalIdList.Count; i++)
		{
			int num = m_globalIdList.get_Item(i);
			if (p2 == num > 0 && m_globalTickListMap.TryGetValue(num, out var value))
			{
				m_tempFloatActionList.AddRange(value);
				for (int j = 0; j < m_tempFloatActionList.Count; j++)
				{
					m_tempFloatActionList.get_Item(j)?.Invoke(p1);
				}
				m_tempFloatActionList.Clear();
			}
		}
	}

	private TickProcess GetTickProcess(int p1)
	{
		m_tickProcessMap.TryGetValue(p1, out var value);
		return value;
	}

	private TickProcess GetTickProcess(Action<TickProcess> p1)
	{
		Dictionary<int, TickProcess>.Enumerator enumerator = m_tickProcessMap.GetEnumerator();
		while (enumerator.MoveNext())
		{
			TickProcess value = enumerator.Current.Value;
			if (value.ContainsAction(p1))
			{
				return value;
			}
		}
		enumerator.Dispose();
		return null;
	}
}
