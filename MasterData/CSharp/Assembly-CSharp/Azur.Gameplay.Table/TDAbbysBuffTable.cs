using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDAbbysBuffTable : TDBaseTable<TDAbbysBuffTable, TDAbbysBuff, int>
{
	protected override string tableName => "abbys_buff";

	protected override string fingerprint => "a212259d4fa53a5b69c8fbaf5f6a1fa3";

	protected override TDAbbysBuff OnGenData(TDAbbysBuff data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(7)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "simpleDesc1", 2 },
			{ "simpleDesc2", 3 },
			{ "icon", 4 },
			{ "buffid", 5 },
			{ "monsterbuffid", 6 }
		};
	}
}
