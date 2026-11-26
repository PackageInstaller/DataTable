using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGuideClickPathTable : TDBaseTable<TDGuideClickPathTable, TDGuideClickPath, int>
{
	protected override string tableName => "guide_click_path";

	protected override string fingerprint => "223780bad9e7a39c5ac4892abc76983a";

	protected override TDGuideClickPath OnGenData(TDGuideClickPath data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "path", 1 },
			{ "subpath", 2 }
		};
	}
}
