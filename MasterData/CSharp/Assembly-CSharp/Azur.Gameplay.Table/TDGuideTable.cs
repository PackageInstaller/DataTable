using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGuideTable : TDBaseTable<TDGuideTable, TDGuide, int>
{
	protected override string tableName => "guide";

	protected override string fingerprint => "1c94a6aea6d0203d1409d5ce213a1534";

	protected override TDGuide OnGenData(TDGuide data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "groupId", 1 }
		};
	}
}
