using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGachaTable : TDBaseTable<TDGachaTable, TDGacha, int>
{
	protected override string tableName => "gacha";

	protected override string fingerprint => "2527b60f3b3322515a2b628edd227d3b";

	protected override TDGacha OnGenData(TDGacha data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(22)
		{
			{ "gachaId", 0 },
			{ "gachaType", 1 },
			{ "gachaName", 2 },
			{ "resourcenamekey", 3 },
			{ "timelimit", 4 },
			{ "tabPic", 5 },
			{ "bannerPic", 6 },
			{ "trialActivity", 7 },
			{ "gachaLimit", 8 },
			{ "probList", 9 },
			{ "guaranteeId", 10 },
			{ "onlyTenPull", 11 },
			{ "tenPullDiscount", 12 },
			{ "specialRule", 13 },
			{ "stepId", 14 },
			{ "upReward", 15 },
			{ "selfChoose", 16 },
			{ "selfChooseLoop", 17 },
			{ "selfChooseRewardlist", 18 },
			{ "selfChooseuplist", 19 },
			{ "selfChooseEntry", 20 },
			{ "paygoodsid", 21 }
		};
	}
}
