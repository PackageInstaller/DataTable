using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDEggPoolitemTable : TDBaseTable<TDEggPoolitemTable, TDEggPoolitem, int>
{
	protected override string tableName => "egg_poolitem";

	protected override string fingerprint => "527c1a51432acdb8c181438c94cea648";

	protected override TDEggPoolitem OnGenData(TDEggPoolitem data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(8)
		{
			{ "id", 0 },
			{ "guaranteegroup5", 1 },
			{ "guaranteegroup4", 2 },
			{ "kipopool1", 3 },
			{ "guaranteegrouprule", 4 },
			{ "kipopool2", 5 },
			{ "kipopool3", 6 },
			{ "kipopool4", 7 }
		};
	}
}
