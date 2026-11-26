using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Gameplay.UI.Util;

namespace Lens.Gameplay.UI;

public class CellMultipleTeamDiffItemParam : UIModuleOptions
{
	public int id;

	public int index;

	public string name;

	public string diffStr;

	public List<List<int>> unlockCondition;

	public List<RangeRewardData> rangeRewardList;

	public List<RewardData> rewardList;

	public override void OnReset()
	{
		base.OnReset();
		id = 0;
		index = -1;
		name = string.Empty;
		diffStr = string.Empty;
		unlockCondition = null;
		rangeRewardList = null;
		rewardList = null;
	}
}
