using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDMountTable : TDBaseTable<TDMountTable, TDMount, int>
{
	protected override string tableName => "mount";

	protected override string fingerprint => "e9655c6abe43709cc3f3163c0ff5014a";

	protected override TDMount OnGenData(TDMount data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(37)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "moveType", 2 },
			{ "defaultMoveType", 3 },
			{ "defaultMoveTypeWater", 4 },
			{ "defaultMoveTypeAir", 5 },
			{ "moveDesc", 6 },
			{ "desc", 7 },
			{ "rarity", 8 },
			{ "controlConfig", 9 },
			{ "icon", 10 },
			{ "defaultSaddle", 11 },
			{ "unlock", 12 },
			{ "unlockCondition", 13 },
			{ "homelevelshow", 14 },
			{ "fast_move_speed", 15 },
			{ "deceleration", 16 },
			{ "max_fly_distance", 17 },
			{ "landing_distance", 18 },
			{ "sprint_cd", 19 },
			{ "collisionType", 20 },
			{ "consume", 21 },
			{ "dashCost", 22 },
			{ "jumpCost", 23 },
			{ "skillCost", 24 },
			{ "min_water_depth", 25 },
			{ "collider_info", 26 },
			{ "skillAbility", 27 },
			{ "craftRange", 28 },
			{ "skillCastType", 29 },
			{ "changeFlyOffset", 30 },
			{ "rideonAirOffset", 31 },
			{ "ParagliderMaxStamina", 32 },
			{ "ParagliderStaminaCost", 33 },
			{ "ParagliderStaminaRecover", 34 },
			{ "ParagliderStaminaGiveOut", 35 },
			{ "isFixedspeed", 36 }
		};
	}
}
