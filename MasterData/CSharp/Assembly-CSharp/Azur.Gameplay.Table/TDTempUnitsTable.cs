using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDTempUnitsTable : TDBaseTable<TDTempUnitsTable, TDTempUnits, int>
{
	protected override string tableName => "temp_units";

	protected override string fingerprint => "1f8c483a5cbd36a82c92366a548f5939";

	protected override TDTempUnits OnGenData(TDTempUnits data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(18)
		{
			{ "id", 0 },
			{ "model_id", 1 },
			{ "unit_type", 2 },
			{ "max_hp", 3 },
			{ "move_speed", 4 },
			{ "acceleration", 5 },
			{ "weight", 6 },
			{ "formation", 7 },
			{ "knock_up_chance", 8 },
			{ "block_knock_up_chance", 9 },
			{ "default_rows", 10 },
			{ "default_columns", 11 },
			{ "default_cooldown", 12 },
			{ "skill_id", 13 },
			{ "vision", 14 },
			{ "weapon_id", 15 },
			{ "groups", 16 },
			{ "status", 17 }
		};
	}
}
