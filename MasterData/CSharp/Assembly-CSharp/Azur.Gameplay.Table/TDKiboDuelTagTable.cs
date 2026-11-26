using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDKiboDuelTagTable : TDBaseTable<TDKiboDuelTagTable, TDKiboDuelTag, int>
{
	protected override string tableName => "kibo_duel_tag";

	protected override string fingerprint => "6ef023f1bdb9f2158b2192a1f8bda546";

	protected override TDKiboDuelTag OnGenData(TDKiboDuelTag data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "attrID", 1 },
			{ "tagName", 2 },
			{ "tagDesc", 3 },
			{ "tagIcon", 4 }
		};
	}
}
