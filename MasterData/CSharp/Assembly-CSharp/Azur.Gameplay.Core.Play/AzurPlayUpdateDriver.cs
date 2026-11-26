using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Azur.Gameplay.Core.Play;

public class AzurPlayUpdateDriver
{
	private Stopwatch m_Monitor;

	private bool m_UseWorldUpdate;

	private int m_UpdateIndex;

	private Dictionary<EPlayPriority, List<BasePlay>> m_UpdateDict;

	private List<BasePlay> m_UpdateBatchList;

	private Dictionary<EPlayPriority, int> m_UpdateLastIndexDict;

	private Dictionary<EPlayPriority, int> m_UpdatePriorityNumDict = new Dictionary<EPlayPriority, int>
	{
		{
			EPlayPriority.High,
			100000000
		},
		{
			EPlayPriority.Common,
			10
		}
	};

	public void Init(bool useWorldUpdate)
	{
		m_UseWorldUpdate = useWorldUpdate;
		m_UpdateDict = new Dictionary<EPlayPriority, List<BasePlay>>();
		m_UpdateLastIndexDict = new Dictionary<EPlayPriority, int>();
		m_UpdateBatchList = new List<BasePlay>();
		m_UpdateIndex = 0;
		m_Monitor = new Stopwatch();
	}

	public void Clear()
	{
		m_UpdateDict.Clear();
		m_UpdateLastIndexDict.Clear();
		m_UpdateBatchList.Clear();
		m_UpdateIndex = 0;
	}

	public void Dispose()
	{
		Clear();
		m_Monitor.Stop();
		m_Monitor = null;
	}

	public void AddUpdatePlay(EPlayPriority priority, BasePlay basePlay)
	{
		if (!m_UpdateDict.TryGetValue(priority, out var value))
		{
			value = new List<BasePlay>();
			m_UpdateDict.Add(priority, value);
		}
		value.Add(basePlay);
	}

	public void RemoveUpdatePlay(BasePlay basePlay)
	{
		foreach (KeyValuePair<EPlayPriority, List<BasePlay>> item in m_UpdateDict)
		{
			item.Value.Remove(basePlay);
		}
		m_UpdateBatchList.Remove(basePlay);
	}

	public bool Tick(float executableTicks)
	{
		return UpdateBatch(executableTicks);
	}

	private void PrepareUpdateBatchList()
	{
		m_UpdateBatchList.Clear();
		m_UpdateIndex = 0;
		foreach (KeyValuePair<EPlayPriority, List<BasePlay>> item in m_UpdateDict)
		{
			EPlayPriority key = item.Key;
			if (m_UpdatePriorityNumDict.TryGetValue(key, out var value))
			{
				List<BasePlay> value2 = item.Value;
				int valueOrDefault = m_UpdateLastIndexDict.GetValueOrDefault(key, 0);
				value = Math.Min(value, value2.Count);
				for (int i = 0; i < value; i++)
				{
					int index = (valueOrDefault + i) % value2.Count;
					m_UpdateBatchList.Add(value2.get_Item(index));
				}
				m_UpdateLastIndexDict.set_Item(key, (valueOrDefault + value) % value2.Count);
			}
		}
	}

	private bool UpdateBatch(float executableTicks)
	{
		long num = 0L;
		for (int i = m_UpdateIndex; i < m_UpdateBatchList.Count; i++)
		{
			m_Monitor.Restart();
			if (m_UseWorldUpdate)
			{
				m_UpdateBatchList.get_Item(i).WorldUpdate();
			}
			else
			{
				m_UpdateBatchList.get_Item(i).Update();
			}
			m_Monitor.Stop();
			num += m_Monitor.ElapsedTicks;
			if ((float)num > executableTicks)
			{
				m_UpdateIndex = i + 1;
				if (m_UpdateIndex >= m_UpdateBatchList.Count)
				{
					PrepareUpdateBatchList();
					return true;
				}
				return false;
			}
		}
		m_Monitor.Reset();
		PrepareUpdateBatchList();
		return true;
	}
}
