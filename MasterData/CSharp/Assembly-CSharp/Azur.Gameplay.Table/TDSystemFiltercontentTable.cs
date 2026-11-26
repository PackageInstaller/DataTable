using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDSystemFiltercontentTable : TDBaseTable<TDSystemFiltercontentTable, TDSystemFiltercontent, int>
{
	protected override string tableName => "system_filtercontent";

	protected override string fingerprint => "1ced67af258c0c25e004ca30da0cb1df";

	protected override TDSystemFiltercontent OnGenData(TDSystemFiltercontent data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "filterContent", 1 },
			{ "EnumId", 2 }
		};
	}
}
