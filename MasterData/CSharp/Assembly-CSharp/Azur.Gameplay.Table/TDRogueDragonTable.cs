using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDRogueDragonTable : TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>
{
	protected override string tableName => "rogue_dragon";

	protected override string fingerprint => "9fd66fcf2d91b4fb04752782bb08249b";

	protected override void ClearExtend()
	{
	}

	protected override TDRogueDragon OnGenData(TDRogueDragon data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(24)
		{
			{ "id", 0 },
			{ "_common", 1 },
			{ "name", 2 },
			{ "quality", 3 },
			{ "order", 4 },
			{ "needCarpTypeNum", 5 },
			{ "newneedCarpTypeNum", 6 },
			{ "needCarpType", 7 },
			{ "needCarpNum", 8 },
			{ "cost", 9 },
			{ "simpleDesc", 10 },
			{ "newsimpleDesc", 11 },
			{ "fullDesc", 12 },
			{ "newfullDesc", 13 },
			{ "buffid", 14 },
			{ "newbuffid", 15 },
			{ "monsterbuffid", 16 },
			{ "littleicon", 17 },
			{ "newlittleicon", 18 },
			{ "bigicon", 19 },
			{ "newbigicon", 20 },
			{ "battleInfoId", 21 },
			{ "battleInfoValue", 22 },
			{ "battleInfoPercentValue", 23 }
		};
	}
}
