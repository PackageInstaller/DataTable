using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDRewardTypeTable : TDBaseTable<TDRewardTypeTable, TDRewardType, int>
{
	protected override string tableName => "reward_type";

	protected override string fingerprint => "bdfa8bfbb17c4328b9fa41afd46c6c29";

	protected override TDRewardType OnGenData(TDRewardType data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "tableName", 1 },
			{ "desc", 2 },
			{ "reviewModeClear_tishen", 3 }
		};
	}
}
