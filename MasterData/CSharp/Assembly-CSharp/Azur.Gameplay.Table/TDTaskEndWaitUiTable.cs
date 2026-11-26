using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDTaskEndWaitUiTable : TDBaseTable<TDTaskEndWaitUiTable, TDTaskEndWaitUi, int>
{
	protected override string tableName => "task_end_wait_ui";

	protected override string fingerprint => "faf8cf0bd6ed86ec05ac4bd735f11019";

	protected override TDTaskEndWaitUi OnGenData(TDTaskEndWaitUi data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "uiName", 1 }
		};
	}
}
