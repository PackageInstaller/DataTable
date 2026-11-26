using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDNewrogueCarpTable : TDBaseTable<TDNewrogueCarpTable, TDNewrogueCarp, int>
{
	protected override string tableName => "newrogue_carp";

	protected override string fingerprint => "a80af87c9bfce313f792fb50a55c4716";

	protected override TDNewrogueCarp OnGenData(TDNewrogueCarp data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(13)
		{
			{ "id", 0 },
			{ "level", 1 },
			{ "levelupID", 2 },
			{ "_common", 3 },
			{ "name", 4 },
			{ "type", 5 },
			{ "sect", 6 },
			{ "quality", 7 },
			{ "simpleDesc", 8 },
			{ "fullDesc", 9 },
			{ "littleicon", 10 },
			{ "bigicon", 11 },
			{ "buffid", 12 }
		};
	}
}
