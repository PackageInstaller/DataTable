using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[DontSerialize]
public class AllAoeDataComponent : BaseComponent
{
	public Dictionary<uint, AoeDataInfo> AllAOEEntityDatas = new Dictionary<uint, AoeDataInfo>();

	public Dictionary<uint, AoeModel> AllAOEEntityModels = new Dictionary<uint, AoeModel>();

	public Dictionary<int, AoeDataInfo> AllNotAOEEntityDatas = new Dictionary<int, AoeDataInfo>();

	public Dictionary<int, AoeModel> AllNotAOEEntityAoeModels = new Dictionary<int, AoeModel>();

	private int NotEntityAOEIndex;

	public void AddAoeDataInfoWithEntity(uint EntityID, AoeDataInfo dataInfo)
	{
		if (!AllAOEEntityDatas.ContainsKey(EntityID))
		{
			AllAOEEntityDatas.Add(EntityID, dataInfo);
		}
	}

	public AoeDataInfo GetAoeDataInfoWithEntity(uint EntityID)
	{
		if (AllAOEEntityDatas.ContainsKey(EntityID))
		{
			return AllAOEEntityDatas[EntityID];
		}
		return null;
	}

	public void RemoveAoeDataInfoWithEntity(uint EntityID)
	{
		if (AllAOEEntityDatas.TryGetValue(EntityID, out AoeDataInfo value))
		{
			AllAOEEntityDatas.Remove(EntityID);
			CommonObjectPool.Instance().RecycleToPool(ref value);
		}
	}

	public int AddAoeDataInfo_NotEntity(AoeDataInfo dataInfo)
	{
		NotEntityAOEIndex++;
		if (!AllNotAOEEntityDatas.ContainsKey(NotEntityAOEIndex))
		{
			AllNotAOEEntityDatas.Add(NotEntityAOEIndex, dataInfo);
		}
		return NotEntityAOEIndex;
	}

	public void RemoveAoeDataInfo_NotEntity(int notEntityAOEIndex)
	{
		if (AllNotAOEEntityDatas.ContainsKey(notEntityAOEIndex))
		{
			AllNotAOEEntityDatas.Remove(notEntityAOEIndex);
		}
	}

	public AoeDataInfo GetAoeDataInfo_NotEntity(int notEntityAOEIndex)
	{
		if (AllNotAOEEntityDatas.ContainsKey(notEntityAOEIndex))
		{
			return AllNotAOEEntityDatas[notEntityAOEIndex];
		}
		return null;
	}

	public void AddAoeModelInfoWithEntity(uint EntityID, AoeModel dataInfo)
	{
		if (!AllAOEEntityModels.ContainsKey(EntityID))
		{
			AllAOEEntityModels.Add(EntityID, dataInfo);
		}
	}

	public AoeModel GetAoeModelInfoWithEntity(uint EntityID)
	{
		if (AllAOEEntityModels.ContainsKey(EntityID))
		{
			return AllAOEEntityModels[EntityID];
		}
		return new AoeModel
		{
			isInit = false
		};
	}

	public void SetAoeModelInfoWithEntity(uint entityID, ref AoeModel aoeModel)
	{
		if (AllAOEEntityModels.ContainsKey(entityID))
		{
			AllAOEEntityModels[entityID] = aoeModel;
		}
	}

	public void RemoveAoeModelInfoWithEntity(uint EntityID)
	{
		if (AllAOEEntityModels.ContainsKey(EntityID))
		{
			AllAOEEntityModels.Remove(EntityID);
		}
	}

	public void AddAoeModelInfo_NotEntity(int notEntityAOEIndex, AoeModel dataInfo)
	{
		if (!AllNotAOEEntityAoeModels.ContainsKey(notEntityAOEIndex))
		{
			AllNotAOEEntityAoeModels.Add(notEntityAOEIndex, dataInfo);
		}
	}

	public void RemoveAoeModelInfo_NotEntity(int notEntityAOEIndex)
	{
		if (AllNotAOEEntityAoeModels.ContainsKey(notEntityAOEIndex))
		{
			AllNotAOEEntityAoeModels.Remove(notEntityAOEIndex);
		}
	}

	public AoeModel GetAoeModelInfo_NotEntity(int notEntityAOEIndex)
	{
		if (AllNotAOEEntityAoeModels.ContainsKey(notEntityAOEIndex))
		{
			return AllNotAOEEntityAoeModels[notEntityAOEIndex];
		}
		return new AoeModel
		{
			isInit = false
		};
	}

	public override void OnReset()
	{
		AllAOEEntityDatas?.Clear();
		AllNotAOEEntityDatas?.Clear();
		AllAOEEntityModels?.Clear();
		AllNotAOEEntityAoeModels?.Clear();
	}
}
