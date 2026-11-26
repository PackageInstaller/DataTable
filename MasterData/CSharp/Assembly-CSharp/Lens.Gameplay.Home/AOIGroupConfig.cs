using System;

namespace Lens.Gameplay.Home;

[Serializable]
public class AOIGroupConfig
{
	public EAOIGroupType GroupType;

	public int MaxTotalCount;

	public AOIEntityConfig[] Entities;

	public AOIGroupConfig(EAOIGroupType groupType, int maxTotalCount, AOIEntityConfig[] entities)
	{
		GroupType = groupType;
		MaxTotalCount = maxTotalCount;
		Entities = entities;
	}
}
