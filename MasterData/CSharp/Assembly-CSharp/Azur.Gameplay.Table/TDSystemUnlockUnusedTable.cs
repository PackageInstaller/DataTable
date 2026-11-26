using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDSystemUnlockUnusedTable : TDBaseTable<TDSystemUnlockUnusedTable, TDSystemUnlockUnused, int>
{
	protected override string tableName => "system_unlock_unused";

	protected override string fingerprint => "f3a7ce04f9588319a8f92f37783232a2";

	protected override TDSystemUnlockUnused OnGenData(TDSystemUnlockUnused data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(15)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "unlockCondi", 2 },
			{ "homeUnlock", 3 },
			{ "lockTips", 4 },
			{ "gmCloseTips", 5 },
			{ "unlockTips", 6 },
			{ "buttonShow", 7 },
			{ "icon", 8 },
			{ "targetParam", 9 },
			{ "dungeon", 10 },
			{ "resourceBar", 11 },
			{ "upOneLevel", 12 },
			{ "param", 13 },
			{ "filterConfig", 14 }
		};
	}
}
