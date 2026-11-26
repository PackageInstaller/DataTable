using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDRogueCarpTable : TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>
{
	protected override string tableName => "rogue_carp";

	protected override string fingerprint => "4547a550780309b4f4d22da29403a0a5";

	protected override void ClearExtend()
	{
	}

	protected override TDRogueCarp OnGenData(TDRogueCarp data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(20)
		{
			{ "id", 0 },
			{ "carpid", 1 },
			{ "level", 2 },
			{ "levelupID", 3 },
			{ "_common", 4 },
			{ "name", 5 },
			{ "simpleName", 6 },
			{ "cost", 7 },
			{ "type", 8 },
			{ "sect", 9 },
			{ "quality", 10 },
			{ "simpleDesc", 11 },
			{ "fullDesc", 12 },
			{ "littleicon", 13 },
			{ "bigicon", 14 },
			{ "buffid", 15 },
			{ "monsterbuffid", 16 },
			{ "battleInfoId", 17 },
			{ "battleInfoValue", 18 },
			{ "battleInfoPercentValue", 19 }
		};
	}
}
