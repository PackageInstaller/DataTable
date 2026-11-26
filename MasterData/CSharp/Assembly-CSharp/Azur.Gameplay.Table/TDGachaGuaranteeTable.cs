using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGachaGuaranteeTable : TDBaseTable<TDGachaGuaranteeTable, TDGachaGuarantee, int>
{
	protected override string tableName => "gacha_guarantee";

	protected override string fingerprint => "0a47f05068ce3e3a004df69b2f7e7e0e";

	protected override TDGachaGuarantee OnGenData(TDGachaGuarantee data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(10)
		{
			{ "guaranteeId", 0 },
			{ "guaranteepoolId", 1 },
			{ "guaranteeType", 2 },
			{ "guaranteeCount", 3 },
			{ "isRepeatable", 4 },
			{ "isInheritable", 5 },
			{ "selfchoose", 6 },
			{ "desc", 7 },
			{ "gacha_pool_type_list", 8 },
			{ "probability_base", 9 }
		};
	}
}
