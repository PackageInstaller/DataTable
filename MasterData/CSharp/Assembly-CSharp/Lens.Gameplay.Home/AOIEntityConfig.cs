using System;

namespace Lens.Gameplay.Home;

[Serializable]
public class AOIEntityConfig
{
	public EAOIEntityType EntityType;

	public EAOIGroupType GroupType;

	public int Priority;

	public int MaxCount;

	public AOIEntityConfig(EAOIEntityType entityType, EAOIGroupType groupType, int priority, int maxCount)
	{
		EntityType = entityType;
		GroupType = groupType;
		Priority = priority;
		MaxCount = maxCount;
	}
}
