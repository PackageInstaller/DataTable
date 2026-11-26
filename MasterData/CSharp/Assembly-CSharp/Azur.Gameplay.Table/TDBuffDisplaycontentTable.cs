using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDBuffDisplaycontentTable : TDBaseTable<TDBuffDisplaycontentTable, TDBuffDisplaycontent, int>
{
	protected override string tableName => "buff_displaycontent";

	protected override string fingerprint => "920111fbe8c983ec4cd69f7684b0be7f";

	protected override TDBuffDisplaycontent OnGenData(TDBuffDisplaycontent data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "buffName", 1 },
			{ "buffResourse", 2 },
			{ "buffDesc", 3 }
		};
	}
}
