using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDItemRewardFormTable : TDBaseTable<TDItemRewardFormTable, TDItemRewardForm, int>
{
	protected override string tableName => "item_reward_form";

	protected override string fingerprint => "8c25d4a30b665f9fea7324d08ee6282a";

	protected override TDItemRewardForm OnGenData(TDItemRewardForm data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "type", 1 },
			{ "subtype", 2 },
			{ "form", 3 }
		};
	}
}
