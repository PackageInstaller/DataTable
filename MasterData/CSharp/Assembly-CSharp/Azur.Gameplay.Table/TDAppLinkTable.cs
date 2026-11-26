using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDAppLinkTable : TDBaseTable<TDAppLinkTable, TDAppLink, int>
{
	protected override string tableName => "app_link";

	protected override string fingerprint => "b9582da0ab3a8229145ac8c8bdcf64ea";

	protected override TDAppLink OnGenData(TDAppLink data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "appId", 0 },
			{ "appSort", 1 },
			{ "appSortMoive", 2 },
			{ "appIcon", 3 },
			{ "QRCodeEnabled", 4 }
		};
	}
}
