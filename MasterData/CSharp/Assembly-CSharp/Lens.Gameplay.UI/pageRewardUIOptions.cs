using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class pageRewardUIOptions : UIOptions
{
	public string title;

	public List<CellBasicItemParams> itemList;

	public List<CellBasicItemParams> rewardList;

	public Action callback;

	public Action closeCallBack;

	public bool useStaticBackground = true;

	public override void OnReset()
	{
		title = "";
		itemList = null;
		rewardList = null;
		callback = null;
		closeCallBack = null;
		useStaticBackground = true;
		base.OnReset();
	}
}
