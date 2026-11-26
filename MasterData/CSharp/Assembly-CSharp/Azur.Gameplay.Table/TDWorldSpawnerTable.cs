using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldSpawnerTable : TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>
{
	protected override string tableName => "world_spawner";

	protected override string fingerprint => "1b5794d73b2f800a51c414138c3adde8";

	protected override void ClearExtend()
	{
	}

	protected override TDWorldSpawner OnGenData(TDWorldSpawner data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(31)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "type", 2 },
			{ "scale", 3 },
			{ "basicType", 4 },
			{ "objectType", 5 },
			{ "openBoxReward", 6 },
			{ "resourceId", 7 },
			{ "spawnerReborn", 8 },
			{ "RefreshCondition", 9 },
			{ "property", 10 },
			{ "aiTree", 11 },
			{ "blueprint", 12 },
			{ "fsm", 13 },
			{ "interactOps", 14 },
			{ "interactParams", 15 },
			{ "weight", 16 },
			{ "worldDifficultyObjLevel", 17 },
			{ "disappearTime", 18 },
			{ "objHeight", 19 },
			{ "icon", 20 },
			{ "sievingType", 21 },
			{ "scanIcon", 22 },
			{ "scanEleType", 23 },
			{ "entityTip", 24 },
			{ "aoiRange", 25 },
			{ "getLimit", 26 },
			{ "expandParams", 27 },
			{ "aoiHeight", 28 },
			{ "collisionType", 29 },
			{ "damageSourceElements", 30 }
		};
	}
}
