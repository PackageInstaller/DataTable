using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Gameplay.UI.Util;

namespace Lens.Gameplay.UI;

public class PageMultipleTeamParams : UIOptions
{
	public int systemId;

	public int dungeonId;

	public int configId;

	public string imgBg;

	public string imgPic;

	public string title;

	public string recommendLevel;

	public int staminaCost;

	public List<CellMultipleTeamStarItemParam> starConditions;

	public List<RangeRewardData> rangeRewardDataList;

	public List<RewardData> rewardDataList;

	public override void OnReset()
	{
		base.OnReset();
		systemId = 0;
		dungeonId = 0;
		configId = 0;
		imgBg = string.Empty;
		imgPic = string.Empty;
		title = string.Empty;
		recommendLevel = string.Empty;
		staminaCost = 0;
		starConditions = null;
		rangeRewardDataList = null;
		rewardDataList = null;
	}
}
