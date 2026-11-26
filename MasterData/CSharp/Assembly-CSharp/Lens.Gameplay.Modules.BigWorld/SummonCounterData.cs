using System.Collections.Generic;
using Lens.Framework;
using UnityEngine.Rendering;

namespace Lens.Gameplay.Modules.BigWorld;

public class SummonCounterData : IClass
{
	private struct SummonInfo
	{
		public ulong summonUid;

		public ulong timeStamp;
	}

	private Dictionary<int, List<SummonInfo>> m_summonInfos = new Dictionary<int, List<SummonInfo>>(6);

	public ESummonCountType summonCountType { get; protected set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void SetSummonCountType(ESummonCountType _summonCountType)
	{
		summonCountType = _summonCountType;
	}

	public void AddSummon(int counterId, ulong uid, ulong timeStamp)
	{
		if (!m_summonInfos.TryGetValue(counterId, out var value))
		{
			value = ListPool<SummonInfo>.Get();
			m_summonInfos.Add(counterId, value);
		}
		value.Add(new SummonInfo
		{
			summonUid = uid,
			timeStamp = timeStamp
		});
	}

	public void RemoveSummon(int configId, ulong uid)
	{
		if (!m_summonInfos.TryGetValue(configId, out var value))
		{
			return;
		}
		for (int i = 0; i < value.Count; i++)
		{
			if (value.get_Item(i).summonUid == uid)
			{
				value.RemoveAt(i);
			}
		}
	}

	public int GetSummonCount(int configId)
	{
		if (m_summonInfos.TryGetValue(configId, out var value))
		{
			return value.Count;
		}
		return 0;
	}

	public void GetSummonedEntities(List<EntityHandle> targets)
	{
		foreach (List<SummonInfo> value in m_summonInfos.Values)
		{
			for (int i = 0; i < value.Count; i++)
			{
				EntityHandle aliveEntityByUUID = EntityManager.GetAliveEntityByUUID(value.get_Item(i).summonUid);
				if (aliveEntityByUUID != null && aliveEntityByUUID.IsValid() && aliveEntityByUUID.GetEntity<AliveEntity>() != null)
				{
					targets.Add(aliveEntityByUUID);
				}
			}
		}
	}

	public ulong GetAndRemoveEarlyEntity(int configId)
	{
		ulong num = ulong.MaxValue;
		ulong result = 0uL;
		int num2 = -1;
		if (m_summonInfos.TryGetValue(configId, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				if (value.get_Item(i).timeStamp < num)
				{
					num = value.get_Item(i).timeStamp;
					result = value.get_Item(i).summonUid;
					num2 = i;
				}
			}
			if (num2 >= 0)
			{
				value.RemoveAt(num2);
			}
		}
		return result;
	}

	public void OnReset()
	{
		foreach (KeyValuePair<int, List<SummonInfo>> summonInfo in m_summonInfos)
		{
			summonInfo.Value.Clear();
			ListPool<SummonInfo>.Release(summonInfo.Value);
		}
		m_summonInfos.Clear();
	}
}
