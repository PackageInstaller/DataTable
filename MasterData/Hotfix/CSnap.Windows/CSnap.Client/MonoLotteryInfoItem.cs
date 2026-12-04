using UnityEngine.UI;

namespace CSnap.Client;

public class MonoLotteryInfoItem : UIMonoBase
{
	public Image imgRewardName;

	public Image imgQuality;

	public Image imgQuality1;

	public Image imgQuality2;

	public UITextMeshPro txtRewardName;

	public UIButton btnPreView;

	public Image imgIcon;

	public UIList_New listPerformance;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgRewardName = GetUIObjectByIndex<Image>(0);
		imgQuality = GetUIObjectByIndex<Image>(1);
		imgQuality1 = GetUIObjectByIndex<Image>(2);
		imgQuality2 = GetUIObjectByIndex<Image>(3);
		txtRewardName = GetUIObjectByIndex<UITextMeshPro>(4);
		btnPreView = GetUIObjectByIndex<UIButton>(5);
		imgIcon = GetUIObjectByIndex<Image>(6);
		listPerformance = GetUIObjectByIndex<UIList_New>(7);
	}
}
