using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDEnemyMarkTable : TDBaseTable<TDEnemyMarkTable, TDEnemyMark, int>
{
	protected override string tableName => "enemy_mark";

	protected override string fingerprint => "9acb652638a701c2ab9a38db86f23812";

	protected override TDEnemyMark OnGenData(TDEnemyMark data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(8)
		{
			{ "id", 0 },
			{ "displaymode", 1 },
			{ "normalmarkParameter", 2 },
			{ "normalnamemarkcolor", 3 },
			{ "normallvmarkcolor", 4 },
			{ "hardmarkParameter", 5 },
			{ "hardnamemarkcolor", 6 },
			{ "hardlvmarkcolor", 7 }
		};
	}
}
