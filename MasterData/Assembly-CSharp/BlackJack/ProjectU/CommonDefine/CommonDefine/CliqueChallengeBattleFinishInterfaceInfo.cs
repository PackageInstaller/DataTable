using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public class CliqueChallengeBattleFinishInterfaceInfo
{
	public List<int> GainAchievements = new List<int>();

	public List<BagItem> CompletedRewards = new List<BagItem>();

	public int LevelId { get; set; }

	public bool FirstPass { get; set; }

	public bool IsWin { get; set; }
}
