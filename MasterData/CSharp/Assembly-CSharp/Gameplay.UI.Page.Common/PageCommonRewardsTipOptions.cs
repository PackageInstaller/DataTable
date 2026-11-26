using System.Collections.Generic;
using Azur.Gameplay.UI;

namespace Gameplay.UI.Page.Common;

public class PageCommonRewardsTipOptions : UIOptions
{
	public string title;

	public List<CommonRewardsItemData> moduleList = new List<CommonRewardsItemData>();

	public int selectIndex;

	public override void OnReset()
	{
		base.OnReset();
		title = string.Empty;
		moduleList?.Clear();
		moduleList = null;
		selectIndex = 0;
	}
}
