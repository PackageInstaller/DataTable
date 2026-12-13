using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class JiuruTowerSweepInterfaceInfo
{
	public JiuruTowerType TowerType;

	public int MaterialIdx;

	public List<BagItem> CompletedRewards = new List<BagItem>();
}
