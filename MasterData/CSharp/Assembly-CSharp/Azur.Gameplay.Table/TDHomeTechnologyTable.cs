using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHomeTechnologyTable : TDBaseTable<TDHomeTechnologyTable, TDHomeTechnology, int>
{
	protected override string tableName => "home_technology";

	protected override string fingerprint => "15b5ee40870fe57f435aa165a3772bb9";

	protected override TDHomeTechnology OnGenData(TDHomeTechnology data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(12)
		{
			{ "id", 0 },
			{ "objName", 1 },
			{ "level", 2 },
			{ "type", 3 },
			{ "point", 4 },
			{ "unlockCondi1", 5 },
			{ "newTechnologyProduct", 6 },
			{ "effectDescription", 7 },
			{ "buffCondition", 8 },
			{ "buffConditionLogic", 9 },
			{ "buffParams", 10 },
			{ "buffId", 11 }
		};
	}
}
