using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Gameplay.UI.Util;

namespace Lens.Gameplay.UI;

public class PageMultipleTeamRewardPreviewParam : UIOptions
{
	public List<CellMultipleTeamStarItemParam> starConditions;

	public List<RangeRewardData> rangeRewardDataList;

	public List<RewardData> rewardDataList;

	public int staminaCost;

	public override void OnReset()
	{
		base.OnReset();
		starConditions = null;
		rangeRewardDataList = null;
		rewardDataList = null;
	}
}
