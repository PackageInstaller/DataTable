using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDRogueHandbookRewardTable : TDBaseTable<TDRogueHandbookRewardTable, TDRogueHandbookReward, int>
{
	protected override string tableName => "rogue_handbook_reward";

	protected override string fingerprint => "372ae31a8c2acfc497e9e16606c632fe";

	protected override TDRogueHandbookReward OnGenData(TDRogueHandbookReward data, int rowOffset)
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
			{ "numrequire", 2 },
			{ "reward", 3 }
		};
	}
}
