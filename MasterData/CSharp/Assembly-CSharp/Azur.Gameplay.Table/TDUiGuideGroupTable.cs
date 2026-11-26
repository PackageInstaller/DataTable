using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDUiGuideGroupTable : TDBaseTable<TDUiGuideGroupTable, TDUiGuideGroup, int>
{
	protected override string tableName => "ui_guide_group";

	protected override string fingerprint => "8657bb6403224939a1b5842fbea9a40f";

	protected override TDUiGuideGroup OnGenData(TDUiGuideGroup data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "taskId", 1 }
		};
	}
}
