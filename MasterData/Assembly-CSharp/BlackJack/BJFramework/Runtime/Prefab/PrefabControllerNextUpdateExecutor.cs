using System;
using System.Collections.Generic;

namespace BlackJack.BJFramework.Runtime.Prefab;

public class PrefabControllerNextUpdateExecutor
{
	private List<Action> m_nextUpdateExecutionList = new List<Action>();

	public void AddNextUpdateExecution(Action _1)
	{
		m_nextUpdateExecutionList.Add(_1);
	}

	public void Tick()
	{
		if (m_nextUpdateExecutionList.Count == 0)
		{
			return;
		}
		List<Action> list = new List<Action>();
		list.AddRange(m_nextUpdateExecutionList);
		m_nextUpdateExecutionList.Clear();
		foreach (Action item in list)
		{
			item?.Invoke();
		}
	}
}
