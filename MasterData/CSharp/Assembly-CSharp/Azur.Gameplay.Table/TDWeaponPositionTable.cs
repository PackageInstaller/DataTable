using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWeaponPositionTable : TDBaseTable<TDWeaponPositionTable, TDWeaponPosition, int>
{
	protected override string tableName => "weapon_position";

	protected override string fingerprint => "da490e02d781b9a766368c97219dba9b";

	protected override TDWeaponPosition OnGenData(TDWeaponPosition data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(10)
		{
			{ "id", 0 },
			{ "stateParameter", 1 },
			{ "stateParameterWorld", 2 },
			{ "stateParameterBattle", 3 },
			{ "stateParameterWorlds", 4 },
			{ "slot", 5 },
			{ "slot_pos", 6 },
			{ "slot_rotate", 7 },
			{ "slot_follow", 8 },
			{ "scale", 9 }
		};
	}
}
