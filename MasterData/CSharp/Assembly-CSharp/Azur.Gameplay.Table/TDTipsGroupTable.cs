using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDTipsGroupTable : TDBaseTable<TDTipsGroupTable, TDTipsGroup, int>
{
	protected override string tableName => "tips_group";

	protected override string fingerprint => "0121cb80684410908f2079f8c2a54658";

	protected override TDTipsGroup OnGenData(TDTipsGroup data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(9)
		{
			{ "id", 0 },
			{ "groupId", 1 },
			{ "tips", 2 },
			{ "bgType", 3 },
			{ "bg", 4 },
			{ "bg01", 5 },
			{ "material", 6 },
			{ "loadingtype", 7 },
			{ "Tipsicon", 8 }
		};
	}
}
