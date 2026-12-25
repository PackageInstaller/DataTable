using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class JiuruTowerBattleFinishInterfaceInfo
{
	public JiuruTowerType TowerType;

	public int LevelId;

	public int SubLevelId;

	public bool IsWin;

	public List<int> GainAchievements = new List<int>();

	public List<BagItem> CompletedRewards = new List<BagItem>();
}
