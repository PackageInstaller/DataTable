using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDNewrogueDragonTable : TDBaseTable<TDNewrogueDragonTable, TDNewrogueDragon, int>
{
	protected override string tableName => "newrogue_dragon";

	protected override string fingerprint => "6a7d497f20d8ea98174f04c0f7773cc8";

	protected override TDNewrogueDragon OnGenData(TDNewrogueDragon data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(10)
		{
			{ "id", 0 },
			{ "_common", 1 },
			{ "name", 2 },
			{ "quality", 3 },
			{ "needCarpTypeNum", 4 },
			{ "simpleDesc", 5 },
			{ "fullDesc", 6 },
			{ "littleicon", 7 },
			{ "bigicon", 8 },
			{ "buffid", 9 }
		};
	}
}
