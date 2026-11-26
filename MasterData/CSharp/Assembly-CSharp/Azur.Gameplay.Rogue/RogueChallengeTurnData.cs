using System.Collections.Generic;
using Azur.Gameplay.Table;

namespace Azur.Gameplay.Rogue;

public class RogueChallengeTurnData
{
	public TDRogueActivity cfg;

	public bool passed;

	public bool unlocked;

	public int difficulty;

	private TDRogueReward rewardCfg;

	private List<TDRogueActivityDifficulty> difficultyCfgGroup;

	public TDRogueReward RewardCfg
	{
		get
		{
			if (rewardCfg == default(TDRogueReward))
			{
				TDRogueTurn data = TDBaseTable<TDRogueTurnTable, TDRogueTurn, int>.GetData(cfg.turnId);
				if (data == default(TDRogueTurn))
				{
					return default;
				}
				foreach (KeyValuePair<int, TDRogueReward> item in TDBaseTable<TDRogueRewardTable, TDRogueReward, int>.GetInstance())
				{
					if (item.Value.rewardGroupId == data.rewardGroupId && item.Value.difficulty == cfg.difficulty)
					{
						rewardCfg = item.Value;
						break;
					}
				}
			}
			return rewardCfg;
		}
	}

	public List<TDRogueActivityDifficulty> DifficultyCfgGroup
	{
		get
		{
			if (difficultyCfgGroup == null)
			{
				difficultyCfgGroup = new List<TDRogueActivityDifficulty>();
				if (RewardCfg == default(TDRogueReward))
				{
					return null;
				}
				foreach (KeyValuePair<int, TDRogueActivityDifficulty> item in TDBaseTable<TDRogueActivityDifficultyTable, TDRogueActivityDifficulty, int>.GetInstance())
				{
					TDRogueActivityDifficulty value = item.Value;
					if (value.difficultygather == RewardCfg.difficultygather)
					{
						difficultyCfgGroup.Add(value);
					}
				}
				difficultyCfgGroup.Sort((TDRogueActivityDifficulty a, TDRogueActivityDifficulty b) => a.levelnum.CompareTo(b.levelnum));
			}
			return difficultyCfgGroup;
		}
	}

	public TDRogueActivityDifficulty GetMaxDiffcultCfg()
	{
		if (DifficultyCfgGroup == null || DifficultyCfgGroup.Count == 0)
		{
			return default;
		}
		return DifficultyCfgGroup.get_Item(DifficultyCfgGroup.Count - 1);
	}
}
