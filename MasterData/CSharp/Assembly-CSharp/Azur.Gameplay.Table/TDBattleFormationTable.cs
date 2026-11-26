using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDBattleFormationTable : TDBaseTable<TDBattleFormationTable, TDBattleFormation, int>
{
	protected override string tableName => "battle_formation";

	protected override string fingerprint => "9963f875ea7c9898f79f94ad8e8b2aca";

	protected override TDBattleFormation OnGenData(TDBattleFormation data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "tag", 2 }
		};
	}
}
