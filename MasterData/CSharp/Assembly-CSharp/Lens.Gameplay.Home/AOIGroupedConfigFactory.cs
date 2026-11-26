using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Home;

public static class AOIGroupedConfigFactory
{
	public static List<AOIGroupConfig> CreateDefaultGroupConfigs()
	{
		List<AOIGroupConfig> list = new List<AOIGroupConfig>();
		list.Add(new AOIGroupConfig(EAOIGroupType.Building, 60, new AOIEntityConfig[2]
		{
			new AOIEntityConfig(EAOIEntityType.ProductionBuilding, EAOIGroupType.Building, 2, 40),
			new AOIEntityConfig(EAOIEntityType.DecorationBuilding, EAOIGroupType.Building, 1, 20)
		}));
		list.Add(new AOIGroupConfig(EAOIGroupType.Crop, 50, new AOIEntityConfig[1]
		{
			new AOIEntityConfig(EAOIEntityType.Plant, EAOIGroupType.Crop, 1, 50)
		}));
		list.Add(new AOIGroupConfig(EAOIGroupType.NPC, 2, new AOIEntityConfig[2]
		{
			new AOIEntityConfig(EAOIEntityType.WanderingNPC, EAOIGroupType.NPC, 1, 2),
			new AOIEntityConfig(EAOIEntityType.BuildingNPC, EAOIGroupType.NPC, 2, 2)
		}));
		list.Add(new AOIGroupConfig(EAOIGroupType.Kipo, 25, new AOIEntityConfig[2]
		{
			new AOIEntityConfig(EAOIEntityType.WorkingKipo, EAOIGroupType.Kipo, 3, 40),
			new AOIEntityConfig(EAOIEntityType.IdleKipo, EAOIGroupType.Kipo, 1, 20)
		}));
		return list;
	}

	public static AOIGroupConfig CreateBuildingGroupConfig(int totalLimit = 60, int productionLimit = 40, int productionPriority = 2, int decorationLimit = 20, int decorationPriority = 1)
	{
		return new AOIGroupConfig(EAOIGroupType.Building, totalLimit, new AOIEntityConfig[2]
		{
			new AOIEntityConfig(EAOIEntityType.ProductionBuilding, EAOIGroupType.Building, productionPriority, productionLimit),
			new AOIEntityConfig(EAOIEntityType.DecorationBuilding, EAOIGroupType.Building, decorationPriority, decorationLimit)
		});
	}

	public static AOIGroupConfig CreateCropGroupConfig(int totalLimit = 50, int plantLimit = 50, int plantPriority = 1)
	{
		return new AOIGroupConfig(EAOIGroupType.Crop, totalLimit, new AOIEntityConfig[1]
		{
			new AOIEntityConfig(EAOIEntityType.Plant, EAOIGroupType.Crop, plantPriority, plantLimit)
		});
	}

	public static AOIGroupConfig CreateNPCGroupConfig(int totalLimit = 2, int wanderingLimit = 2, int wanderingPriority = 1, int buildingLimit = 2, int buildingPriority = 2)
	{
		return new AOIGroupConfig(EAOIGroupType.NPC, totalLimit, new AOIEntityConfig[2]
		{
			new AOIEntityConfig(EAOIEntityType.WanderingNPC, EAOIGroupType.NPC, wanderingPriority, wanderingLimit),
			new AOIEntityConfig(EAOIEntityType.BuildingNPC, EAOIGroupType.NPC, buildingPriority, buildingLimit)
		});
	}

	public static AOIGroupConfig CreateKipoGroupConfig(int totalLimit = 25, int workingLimit = 40, int workingPriority = 3, int idleLimit = 20, int idlePriority = 1)
	{
		return new AOIGroupConfig(EAOIGroupType.Kipo, totalLimit, new AOIEntityConfig[2]
		{
			new AOIEntityConfig(EAOIEntityType.WorkingKipo, EAOIGroupType.Kipo, workingPriority, workingLimit),
			new AOIEntityConfig(EAOIEntityType.IdleKipo, EAOIGroupType.Kipo, idlePriority, idleLimit)
		});
	}

	public static int GetDefaultMaxAOIDistance()
	{
		return 125;
	}

	public static int GetRecommendedCellSize(float maxAOIDistance = 125f)
	{
		return Mathf.Max(1, (int)(maxAOIDistance / 10f));
	}
}
