using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public class CliqueChallengeBattleFinishResult
{
	public List<int> GainAchievements = new List<int>();

	public List<BagItem> CompletedRewards = new List<BagItem>();

	public int ErrCode { get; set; }

	public bool IsWin { get; set; }

	public bool FirstPass { get; set; }

	public BattleResultStatInfo StatInfo { get; set; }
}
