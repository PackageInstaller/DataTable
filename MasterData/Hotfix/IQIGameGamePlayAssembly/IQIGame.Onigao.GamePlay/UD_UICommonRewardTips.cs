using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_UICommonRewardTips : UIBaseData
{
	public IReadOnlyList<int> rewardList { get; set; }

	public static UD_UICommonRewardTips Create(IReadOnlyList<int> cfgRewardList)
	{
		UD_UICommonRewardTips uD_UICommonRewardTips = ClassPool<UD_UICommonRewardTips>.Get();
		uD_UICommonRewardTips.rewardList = cfgRewardList;
		return uD_UICommonRewardTips;
	}

	public override void OnPoolReset()
	{
		rewardList = null;
	}
}
