using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDQuickbarItemTable : TDBaseTable<TDQuickbarItemTable, TDQuickbarItem, int>
{
	protected override string tableName => "quickbar_item";

	protected override string fingerprint => "891971c1aac9a4474ec445a83b757858";

	protected override TDQuickbarItem OnGenData(TDQuickbarItem data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "isQuickBarNeedConfirm", 1 },
			{ "QuickBarTipsText", 2 }
		};
	}
}
