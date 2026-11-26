using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDCommonBannerTable : TDBaseTable<TDCommonBannerTable, TDCommonBanner, int>
{
	protected override string tableName => "common_banner";

	protected override string fingerprint => "e54f7a7cc2d66b9b937e9e7e4c5aa7a5";

	protected override TDCommonBanner OnGenData(TDCommonBanner data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(8)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "order", 2 },
			{ "pic", 3 },
			{ "show", 4 },
			{ "type", 5 },
			{ "param", 6 },
			{ "timelimitId", 7 }
		};
	}
}
