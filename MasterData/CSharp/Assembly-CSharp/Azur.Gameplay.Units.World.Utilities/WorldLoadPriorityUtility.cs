using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using YooAsset;

namespace Azur.Gameplay.Units.World.Utilities;

public static class WorldLoadPriorityUtility
{
	public static readonly Dictionary<EWorldObjectType, string> itemObjectTypeAssetLoadPriorityMap = new Dictionary<EWorldObjectType, string>
	{
		{
			EWorldObjectType.CollisionAirWall,
			"World_Significant_Item"
		},
		{
			EWorldObjectType.CommonAirWall,
			"World_Significant_Item"
		},
		{
			EWorldObjectType.TransferPointSmall,
			"World_Visual_Focus_Item"
		},
		{
			EWorldObjectType.TransferPointSecondary,
			"World_Visual_Focus_Item"
		},
		{
			EWorldObjectType.WorkingPoint,
			"World_Explore_Guide_Item"
		},
		{
			EWorldObjectType.WildBuffPoint,
			"World_Explore_Guide_Item"
		},
		{
			EWorldObjectType.NestCoopPoint,
			"World_Explore_Guide_Item"
		},
		{
			EWorldObjectType.RepairItem,
			"World_Explore_Item"
		},
		{
			EWorldObjectType.KiboEgg,
			"World_Explore_Item"
		},
		{
			EWorldObjectType.Chest,
			"World_Explore_Item"
		},
		{
			EWorldObjectType.ChestWooden,
			"World_Explore_Item"
		},
		{
			EWorldObjectType.ChestSilver,
			"World_Explore_Item"
		},
		{
			EWorldObjectType.ChestIron,
			"World_Explore_Item"
		},
		{
			EWorldObjectType.ChestGold,
			"World_Explore_Item"
		},
		{
			EWorldObjectType.Oculus,
			"World_Explore_Item"
		},
		{
			EWorldObjectType.BreakableItem,
			"World_Breakable_Item"
		}
	};

	public static bool TryGetLoadPriority(int worldMapId, int spawnerId, bool isDynamic, out LoadPriority loadPriority)
	{
		loadPriority = LoadPriority.Low;
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(spawnerId);
		if (data == null)
		{
			return false;
		}
		EWorldObjectType objectType = (EWorldObjectType)data.objectType;
		if (objectType == EWorldObjectType.Playable || objectType == EWorldObjectType.FixedEnemies || objectType == EWorldObjectType.AffixBoss || objectType == EWorldObjectType.RandomEnemies)
		{
			return false;
		}
		TDWorldmap value = default;
		if (!isDynamic)
		{
			value = TDWorldmapTable.GetData(worldMapId, AzurWorld.Instance.CurWorldId);
			if (value == null)
			{
				return false;
			}
		}
		if (data.basicType == 1)
		{
			if (AzurWorld.worldNpcMgr.IsNpcImportant(worldMapId, isDynamic))
			{
				loadPriority = AssetLoadPriority.GetPriority("World_Significant_Npc");
			}
			else
			{
				loadPriority = AssetLoadPriority.GetPriority("World_Optional_Npc");
			}
			return true;
		}
		if (data.basicType == 2)
		{
			string value2;
			if (!isDynamic && value.AlwaysShow)
			{
				loadPriority = AssetLoadPriority.GetPriority("World_Visual_Focus_Item");
			}
			else if (itemObjectTypeAssetLoadPriorityMap.TryGetValue(objectType, out value2))
			{
				loadPriority = AssetLoadPriority.GetPriority(value2);
			}
			else
			{
				loadPriority = AssetLoadPriority.GetPriority("World_Common_Item");
			}
			return true;
		}
		return false;
	}
}
