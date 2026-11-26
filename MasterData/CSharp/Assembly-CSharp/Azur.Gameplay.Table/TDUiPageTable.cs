using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDUiPageTable : TDBaseTable<TDUiPageTable, TDUiPage, int>
{
	protected override string tableName => "ui_page";

	protected override string fingerprint => "97abd50891b20e13631c2391a2558159";

	protected override TDUiPage OnGenData(TDUiPage data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "pageName", 1 },
			{ "activeGroup", 2 },
			{ "groupDes", 3 }
		};
	}
}
