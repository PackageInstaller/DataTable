using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDSystemSorttypeTable : TDBaseTable<TDSystemSorttypeTable, TDSystemSorttype, int>
{
	protected override string tableName => "system_sorttype";

	protected override string fingerprint => "931294d394cf542569dce8cc252d3b05";

	protected override TDSystemSorttype OnGenData(TDSystemSorttype data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "sortTypeName", 1 },
			{ "sortPara", 2 },
			{ "isAscending", 3 },
			{ "optionIcon", 4 },
			{ "maskType", 5 }
		};
	}
}
