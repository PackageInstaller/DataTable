using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPhotographParamTable : TDBaseTable<TDPhotographParamTable, TDPhotographParam, int>
{
	protected override string tableName => "photograph_param";

	protected override string fingerprint => "dcf455f335cecaa1a0ed00f79f388c9f";

	protected override TDPhotographParam OnGenData(TDPhotographParam data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(12)
		{
			{ "id", 0 },
			{ "groupId", 1 },
			{ "sequence", 2 },
			{ "name", 3 },
			{ "systemUnlock", 4 },
			{ "paramType", 5 },
			{ "show", 6 },
			{ "param", 7 },
			{ "paramMin", 8 },
			{ "paramMax", 9 },
			{ "icon", 10 },
			{ "type", 11 }
		};
	}
}
