using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDBattlePassRewardTable : TDBaseTable<TDBattlePassRewardTable, TDBattlePassReward, int>
{
	protected override string tableName => "battle_pass_reward";

	protected override string fingerprint => "aace72761e42bef040c4ca141c913539";

	protected override TDBattlePassReward OnGenData(TDBattlePassReward data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(7)
		{
			{ "id", 0 },
			{ "teamId", 1 },
			{ "level", 2 },
			{ "commonReward", 3 },
			{ "advancedReward", 4 },
			{ "soulessenceMark", 5 },
			{ "special", 6 }
		};
	}
}
