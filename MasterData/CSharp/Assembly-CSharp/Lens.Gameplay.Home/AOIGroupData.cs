using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Log;

namespace Lens.Gameplay.Home;

public class AOIGroupData
{
	private Dictionary<int, AOIEntityData> m_EntityDataMap;

	public List<EAOIEntityType> EntityTypes;

	public EAOIGroupType GroupType { get; private set; }

	public AOIGroupConfig GroupConfig { get; private set; }

	public int MaxAOIDistance { get; private set; }

	public int MaxTotalCount => GroupConfig.MaxTotalCount;

	public void SetMaxTotalCount(int maxCount)
	{
		if (maxCount < 0)
		{
			MJLog.LogError("[AOI] 分组 {0} 的总上限不能小于0", GroupType, ELogModule.Home);
			return;
		}
		GroupConfig.MaxTotalCount = maxCount;
		int num = 0;
		if (GroupConfig.Entities != null)
		{
			AOIEntityConfig[] entities = GroupConfig.Entities;
			foreach (AOIEntityConfig aOIEntityConfig in entities)
			{
				num += aOIEntityConfig.MaxCount;
			}
		}
	}

	public void SetEntityMaxCount(EAOIEntityType entityType, int maxCount)
	{
		AOIEntityData entityData = GetEntityData(entityType);
		if (entityData == null)
		{
			MJLog.LogError("[AOI] 个体类型 {0} 不存在于分组 {1}", entityType, GroupType, ELogModule.Home);
			return;
		}
		if (maxCount < 0)
		{
			MJLog.LogError("[AOI] 个体 {0} 的上限不能小于0", entityType, ELogModule.Home);
			return;
		}
		entityData.SetMaxCount(maxCount);
		int num = 0;
		if (GroupConfig.Entities != null)
		{
			AOIEntityConfig[] entities = GroupConfig.Entities;
			foreach (AOIEntityConfig aOIEntityConfig in entities)
			{
				num += aOIEntityConfig.MaxCount;
			}
		}
	}

	public AOIGroupData(AOIGroupConfig config, int maxAOIDistance)
	{
		MaxAOIDistance = maxAOIDistance * maxAOIDistance;
		GroupType = config.GroupType;
		GroupConfig = config;
		m_EntityDataMap = new Dictionary<int, AOIEntityData>();
		EntityTypes = new List<EAOIEntityType>(config.Entities.Length);
		int num = 0;
		if (config.Entities != null)
		{
			AOIEntityConfig[] entities = config.Entities;
			foreach (AOIEntityConfig aOIEntityConfig in entities)
			{
				AOIEntityData value = new AOIEntityData(aOIEntityConfig);
				EAOIEntityType entityType = aOIEntityConfig.EntityType;
				m_EntityDataMap.set_Item((int)entityType, value);
				EntityTypes.Add(entityType);
				num += aOIEntityConfig.MaxCount;
			}
		}
	}

	public AOIEntityData GetEntityData(EAOIEntityType entityType)
	{
		m_EntityDataMap.TryGetValue((int)entityType, out var value);
		return value;
	}

	public List<AOIEntityData> GetAllEntityData()
	{
		return m_EntityDataMap.Values.ToList();
	}
}
