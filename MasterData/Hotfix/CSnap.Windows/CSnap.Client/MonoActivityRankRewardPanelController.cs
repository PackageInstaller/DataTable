using UnityEngine;

namespace CSnap.Client;

public class MonoActivityRankRewardPanelController : UIMonoBase
{
	public Transform Root;

	public Transform SimpleReturnBgBtnItem;

	public UITextMeshPro txtTitle;

	public Transform ComReturnBtnItem;

	public UIScrollView scrollRankReward;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		SimpleReturnBgBtnItem = GetUIObjectByIndex<Transform>(1);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(2);
		ComReturnBtnItem = GetUIObjectByIndex<Transform>(3);
		scrollRankReward = GetUIObjectByIndex<UIScrollView>(4);
	}
}
