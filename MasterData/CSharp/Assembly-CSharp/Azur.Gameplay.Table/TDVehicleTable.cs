using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDVehicleTable : TDBaseTable<TDVehicleTable, TDVehicle, int>
{
	protected override string tableName => "vehicle";

	protected override string fingerprint => "67fad0107658fdd934a493eb9f3ecd1e";

	protected override TDVehicle OnGenData(TDVehicle data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(39)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "desc", 2 },
			{ "rarity", 3 },
			{ "icon", 4 },
			{ "moveDesc", 5 },
			{ "vehiclePixelIcon", 6 },
			{ "vehicleshoptag", 7 },
			{ "vehiclePixelPosition", 8 },
			{ "shopunitPositionGet", 9 },
			{ "shopunitRotationGet", 10 },
			{ "shopunitScale", 11 },
			{ "vehicleShopIcon", 12 },
			{ "shopdesc", 13 },
			{ "vehicleGetBg", 14 },
			{ "baseAttributeId", 15 },
			{ "unitId", 16 },
			{ "moveType", 17 },
			{ "defaultMoveType", 18 },
			{ "defaultMoveTypeWater", 19 },
			{ "defaultMoveTypeAir", 20 },
			{ "controlConfig", 21 },
			{ "riderAnimatorModeType", 22 },
			{ "saddleOffsetbyRider", 23 },
			{ "riderStateNamePrefix", 24 },
			{ "bulletFiringActionType", 25 },
			{ "scalebyRider", 26 },
			{ "landing_distance", 27 },
			{ "sprint_cd", 28 },
			{ "collisionType", 29 },
			{ "min_water_depth", 30 },
			{ "collider_info", 31 },
			{ "changeFlyOffset", 32 },
			{ "rideonAirOffset", 33 },
			{ "ParagliderMaxStamina", 34 },
			{ "ParagliderStaminaCost", 35 },
			{ "ParagliderStaminaRecover", 36 },
			{ "ParagliderStaminaGiveOut", 37 },
			{ "isFixedspeed", 38 }
		};
	}
}
