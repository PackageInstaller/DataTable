using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class PreviewLevelBattleFinishInterfaceInfo
{
	public int CardPoolId;

	public int LevelId;

	public bool IsWin;

	public List<int> GainAchievements = new List<int>();

	public List<BagItem> CompletedRewards = new List<BagItem>();

	public List<BagItem> AchievementRewards = new List<BagItem>();
}
