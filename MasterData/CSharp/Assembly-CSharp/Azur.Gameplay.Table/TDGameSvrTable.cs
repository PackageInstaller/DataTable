using System.Collections.Generic;
using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public class TDGameSvrTable : TDBaseTable<TDGameSvrTable, TDGameSvr, VString>
{
	protected override string tableName => "game_svr";

	protected override string fingerprint => "898edc6ebb0644c31a8ab0de63ab1228";

	protected override TDGameSvr OnGenData(TDGameSvr data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "title", 0 },
			{ "type", 1 },
			{ "value", 2 }
		};
	}
}
