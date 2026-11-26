using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDRewardOptionTable : TDBaseTable<TDRewardOptionTable, TDRewardOption, int>
{
	protected override string tableName => "reward_option";

	protected override string fingerprint => "2ec3ad9188e20662632af64d61df8756";

	protected override void ClearExtend()
	{
	}

	protected override TDRewardOption OnGenData(TDRewardOption data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "fragmentId", 1 },
			{ "optionIndex", 2 },
			{ "step", 3 },
			{ "unlockCondition", 4 }
		};
	}
}
