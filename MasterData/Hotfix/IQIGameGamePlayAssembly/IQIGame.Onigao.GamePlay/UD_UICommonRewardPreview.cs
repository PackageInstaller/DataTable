using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_UICommonRewardPreview : UIBaseData
{
	public IReadOnlyList<int> rewardList { get; set; }

	public static UD_UICommonRewardPreview Create(IReadOnlyList<int> cfgRewardList)
	{
		UD_UICommonRewardPreview uD_UICommonRewardPreview = ClassPool<UD_UICommonRewardPreview>.Get();
		uD_UICommonRewardPreview.rewardList = cfgRewardList;
		return uD_UICommonRewardPreview;
	}

	public override void OnPoolReset()
	{
		rewardList = null;
	}
}
