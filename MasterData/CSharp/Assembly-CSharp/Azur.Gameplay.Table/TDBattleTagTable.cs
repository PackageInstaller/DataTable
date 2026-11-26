using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDBattleTagTable : TDBaseTable<TDBattleTagTable, TDBattleTag, int>
{
	protected override string tableName => "battle_tag";

	protected override string fingerprint => "67e0cab4e7656e74c04339ed44f43bce";

	protected override TDBattleTag OnGenData(TDBattleTag data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "type", 1 },
			{ "title", 2 },
			{ "desc", 3 },
			{ "color", 4 },
			{ "battle", 5 }
		};
	}
}
