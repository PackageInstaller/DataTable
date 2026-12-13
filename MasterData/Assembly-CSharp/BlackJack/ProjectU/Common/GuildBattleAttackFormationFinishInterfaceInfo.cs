using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class GuildBattleAttackFormationFinishInterfaceInfo
{
	public int TeamIdx;

	public int Score;

	public bool IsWin;

	public List<int> GainAchievements = new List<int>();

	public List<BagItem> CompletedRewards = new List<BagItem>();

	public int AddSweepStorageCount;
}
