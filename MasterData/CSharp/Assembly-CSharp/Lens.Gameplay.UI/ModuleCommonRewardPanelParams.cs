using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Gameplay.UI.Util;

namespace Lens.Gameplay.UI;

public class ModuleCommonRewardPanelParams : UIModuleOptions
{
	public List<RewardData> rewardList;

	public Action closeCallback;

	public bool useCloseBgBtn;

	public string title;

	public DataConst.RewardState rewardState;

	public string title_eng_key;

	public override void OnReset()
	{
		base.OnReset();
		rewardList = null;
		closeCallback = null;
		useCloseBgBtn = false;
		title = "";
		title_eng_key = "";
		rewardState = DataConst.RewardState.None;
	}
}
