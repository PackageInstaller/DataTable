using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class pageBagExpiredTipUIOptions : UIOptions
{
	public List<CellBasicItemParams> itemList;

	public List<CellBasicItemParams> rewardList;

	public Action closeCallBack;

	public override void OnReset()
	{
		itemList = null;
		rewardList = null;
		closeCallBack = null;
		base.OnReset();
	}
}
