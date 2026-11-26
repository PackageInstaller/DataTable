using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDUiGuideTable : TDBaseTable<TDUiGuideTable, TDUiGuide, int>
{
	protected override string tableName => "ui_guide";

	protected override string fingerprint => "2cd86bb9e79b4f3854daa07303847340";

	protected override TDUiGuide OnGenData(TDUiGuide data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "groupId", 1 },
			{ "ui", 2 },
			{ "item", 3 },
			{ "position", 4 },
			{ "sequence", 5 }
		};
	}
}
