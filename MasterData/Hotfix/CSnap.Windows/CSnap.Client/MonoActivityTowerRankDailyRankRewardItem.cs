using UnityEngine;

namespace CSnap.Client;

public class MonoActivityTowerRankDailyRankRewardItem : UIMonoBase
{
	public GameObject goNormalBg;

	public GameObject goSelectBg;

	public UITextMeshPro txtRewardRange;

	public UIList_New listRewardList;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goNormalBg = GetUIObjectByIndex<Transform>(0).gameObject;
		goSelectBg = GetUIObjectByIndex<Transform>(1).gameObject;
		txtRewardRange = GetUIObjectByIndex<UITextMeshPro>(2);
		listRewardList = GetUIObjectByIndex<UIList_New>(3);
	}
}
