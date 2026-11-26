using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDProfessionTable : TDBaseTable<TDProfessionTable, TDProfession, int>
{
	protected override string tableName => "profession";

	protected override string fingerprint => "d3a764ac4cc8032b10275a98a9aaf89b";

	protected override TDProfession OnGenData(TDProfession data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "icon", 2 },
			{ "desc", 3 }
		};
	}
}
