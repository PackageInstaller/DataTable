using UnityEngine.UI;

namespace CSnap.Client;

public class MonoSeasonRankRewardPanelController : UIMonoBase
{
	public UIButton btnClose;

	public RawImage rawimgRankNum;

	public UIList_New listReward;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnClose = GetUIObjectByIndex<UIButton>(0);
		rawimgRankNum = GetUIObjectByIndex<RawImage>(1);
		listReward = GetUIObjectByIndex<UIList_New>(2);
	}
}
