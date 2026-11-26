using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDBattleTacticsTable : TDBaseTable<TDBattleTacticsTable, TDBattleTactics, int>
{
	protected override string tableName => "battle_tactics";

	protected override string fingerprint => "fcd406222dcccc7f39f52ff15337ca7d";

	protected override TDBattleTactics OnGenData(TDBattleTactics data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "content", 2 },
			{ "_", 3 }
		};
	}
}
