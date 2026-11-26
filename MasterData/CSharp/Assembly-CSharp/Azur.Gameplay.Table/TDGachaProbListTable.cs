using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGachaProbListTable : TDBaseTable<TDGachaProbListTable, TDGachaProbList, int>
{
	protected override string tableName => "gacha_prob_list";

	protected override string fingerprint => "787eb2aa0d713c6e449722ecf9dd6d6e";

	protected override TDGachaProbList OnGenData(TDGachaProbList data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(12)
		{
			{ "probList", 0 },
			{ "probability_SSR", 1 },
			{ "probability_SR", 2 },
			{ "probability_R", 3 },
			{ "ratio_up_SSR_hero", 4 },
			{ "ratio_up_SSR_soulessence", 5 },
			{ "ratio_nonUP_SSR_hero", 6 },
			{ "ratio_nonUP_SSR_soulessence", 7 },
			{ "ratio_up_SR_hero", 8 },
			{ "ratio_up_SR_soulessence", 9 },
			{ "ratio_nonUP_SR_hero", 10 },
			{ "ratio_nonUP_SR_soulessence", 11 }
		};
	}
}
