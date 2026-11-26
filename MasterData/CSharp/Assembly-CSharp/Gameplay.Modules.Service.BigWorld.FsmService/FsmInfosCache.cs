using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Protocal.Cs;

namespace Gameplay.Modules.Service.BigWorld.FsmService;

public class FsmInfosCache
{
	private Dictionary<ulong, FsmStateChangeData> m_stateChangesCache = new Dictionary<ulong, FsmStateChangeData>(8);

	private Dictionary<ulong, List<FsmParamChangeData>> m_paramChangesCache = new Dictionary<ulong, List<FsmParamChangeData>>(8);

	public void AddStateChange(FsmStateChange fsmStateChange)
	{
		m_stateChangesCache.set_Item(fsmStateChange.targetId, new FsmStateChangeData(fsmStateChange));
	}

	public void AddParamChange(FsmParamChange fsmParamChange)
	{
		if (!m_paramChangesCache.TryGetValue(fsmParamChange.targetId, out var value))
		{
			value = AzurCollectionPool<List<FsmParamChangeData>, FsmParamChangeData>.Get();
			m_paramChangesCache.Add(fsmParamChange.targetId, value);
		}
		if (!IsParamChangeDataExist(value, fsmParamChange))
		{
			FsmParamChangeData item = new FsmParamChangeData(fsmParamChange);
			if (fsmParamChange.paramType == 9)
			{
				value.Add(item);
			}
			else
			{
				value.Insert(0, item);
			}
		}
	}

	private bool IsParamChangeDataExist(List<FsmParamChangeData> fsmParamChanges, FsmParamChange fsmParamChange)
	{
		for (int i = 0; i < fsmParamChanges.Count; i++)
		{
			if (fsmParamChanges.get_Item(i).paramType == fsmParamChange.paramType && fsmParamChanges.get_Item(i).paramNameIndex == fsmParamChange.paramNameIndex)
			{
				fsmParamChanges.set_Item(i, new FsmParamChangeData(fsmParamChange));
				return true;
			}
		}
		return false;
	}

	public bool GetStateChangesCache(ulong uuid, out FsmStateChangeData fsmStateChangeData)
	{
		if (m_stateChangesCache.TryGetValue(uuid, out fsmStateChangeData))
		{
			if (fsmStateChangeData.sourceStateType != 0)
			{
				return fsmStateChangeData.targetStateType != 0;
			}
			return false;
		}
		return false;
	}

	public List<FsmParamChangeData> GetParamChangesCache(ulong uuid)
	{
		return m_paramChangesCache.GetValueOrDefault(uuid);
	}

	public void ClearFsmInfosCache(ulong uuid)
	{
		m_stateChangesCache.Remove(uuid);
		if (m_paramChangesCache.TryGetValue(uuid, out var value))
		{
			value.Clear();
			m_paramChangesCache.Remove(uuid);
			AzurCollectionPool<List<FsmParamChangeData>, FsmParamChangeData>.Release(value);
		}
	}

	public void ClearFsmInfosCache()
	{
		foreach (KeyValuePair<ulong, List<FsmParamChangeData>> item in m_paramChangesCache)
		{
			item.Value.Clear();
			AzurCollectionPool<List<FsmParamChangeData>, FsmParamChangeData>.Release(item.Value);
		}
		m_stateChangesCache.Clear();
		m_paramChangesCache.Clear();
	}
}
