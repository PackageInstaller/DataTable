using System.Collections.Generic;
using Gameplay.UI.Page.Common;

namespace Gameplay.UI.Page.Map.BigMap.Module;

public sealed class ExploreRewardCellData
{
	public bool go_curLevel;

	public string levelIcon = string.Empty;

	public bool ifFly;

	public List<CellEntrustRewardData> rewardList = new List<CellEntrustRewardData>();
}
