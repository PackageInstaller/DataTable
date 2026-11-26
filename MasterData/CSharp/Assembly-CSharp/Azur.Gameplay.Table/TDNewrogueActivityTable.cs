using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDNewrogueActivityTable : TDBaseTable<TDNewrogueActivityTable, TDNewrogueActivity, int>
{
	protected override string tableName => "newrogue_activity";

	protected override string fingerprint => "04840edd3af12abf1e93e431ae84106f";

	protected override TDNewrogueActivity OnGenData(TDNewrogueActivity data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(14)
		{
			{ "id", 0 },
			{ "mode", 1 },
			{ "difficulty", 2 },
			{ "prelevel", 3 },
			{ "name", 4 },
			{ "begintime", 5 },
			{ "endtime", 6 },
			{ "getCurrencyText", 7 },
			{ "rewardDisplay", 8 },
			{ "firstPassReward", 9 },
			{ "initialEffect", 10 },
			{ "initialEffectDetails", 11 },
			{ "enemy", 12 },
			{ "levelPath", 13 }
		};
	}
}
