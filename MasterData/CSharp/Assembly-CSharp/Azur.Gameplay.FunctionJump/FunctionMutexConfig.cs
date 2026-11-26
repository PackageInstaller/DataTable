using System.Collections.Generic;
using Azur.Gameplay.Table;

namespace Azur.Gameplay.FunctionJump;

public class FunctionMutexConfig
{
	private readonly Dictionary<int, List<int>> m_GroupCache = new Dictionary<int, List<int>>();

	private readonly Dictionary<int, int> m_MutexGroupIdCache = new Dictionary<int, int>();

	private readonly Dictionary<int, List<int>> m_FinalMutexCache = new Dictionary<int, List<int>>();

	public List<int> GetFunctionIdsInGroup(int groupId)
	{
		if (groupId <= 0)
		{
			return null;
		}
		if (m_GroupCache.TryGetValue(groupId, out var value))
		{
			return value;
		}
		TDFunctionGroup data = TDBaseTable<TDFunctionGroupTable, TDFunctionGroup, int>.GetData(groupId);
		List<int> list = ((data != null) ? (data.functionIds ?? new List<int>()) : new List<int>());
		m_GroupCache.set_Item(groupId, list);
		return list;
	}

	public int GetMutexGroupId(int functionId)
	{
		if (m_MutexGroupIdCache.TryGetValue(functionId, out var value))
		{
			return value;
		}
		TDFunctionMutex data = TDBaseTable<TDFunctionMutexTable, TDFunctionMutex, int>.GetData(functionId);
		int num = ((data != null) ? data.groupId : 0);
		m_MutexGroupIdCache.set_Item(functionId, num);
		return num;
	}

	public List<int> GetMutexFunctionIds(int functionId)
	{
		if (m_FinalMutexCache.TryGetValue(functionId, out var value))
		{
			return value;
		}
		int mutexGroupId = GetMutexGroupId(functionId);
		List<int> functionIdsInGroup = GetFunctionIdsInGroup(mutexGroupId);
		m_FinalMutexCache.set_Item(functionId, functionIdsInGroup);
		return functionIdsInGroup;
	}

	public void ClearCache()
	{
		m_GroupCache.Clear();
		m_MutexGroupIdCache.Clear();
		m_FinalMutexCache.Clear();
	}
}
