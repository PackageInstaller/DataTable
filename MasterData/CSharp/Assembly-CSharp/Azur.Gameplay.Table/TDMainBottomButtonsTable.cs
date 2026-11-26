using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDMainBottomButtonsTable : TDBaseTable<TDMainBottomButtonsTable, TDMainBottomButtons, int>
{
	protected override string tableName => "main_bottom_buttons";

	protected override string fingerprint => "97b46936ec5cc01547e9d58476c3ca4f";

	protected override TDMainBottomButtons OnGenData(TDMainBottomButtons data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(8)
		{
			{ "id", 0 },
			{ "icon", 1 },
			{ "text", 2 },
			{ "decorateText", 3 },
			{ "exitText", 4 },
			{ "exitDecorateText", 5 },
			{ "bottomOrder", 6 },
			{ "extendOrder", 7 }
		};
	}
}
