using System.Collections.Generic;

namespace Gameplay.UI.Page.Common;

public class CommonRewardsItemData
{
	public bool isStar;

	public int number;

	public string reward_icon;

	public bool isSelect;

	public string txt_content;

	public string reward_tips;

	public string reward_content;

	public List<CellEntrustRewardData> rewardList = new List<CellEntrustRewardData>();
}
